using System.Net;
using System.Net.Http.Headers;

namespace RinconIndie.Web.Services;

/// <summary>
/// Se ejecuta en TODAS las peticiones a la API: agrega el token (Authorization: Bearer ...)
/// y, si la API responde 401 con una sesión iniciada, cierra la sesión (token vencido o inválido).
/// </summary>
public class ApiAuthorizationHandler(SessionState session) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Espera a que la sesión guardada en el navegador esté cargada antes de decidir si hay token.
        await session.InitializeAsync();

        var token = session.Token;
        var sentToken = !string.IsNullOrEmpty(token);
        if (sentToken)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        // El login y el registro no envían token, así que un 401 ahí (credenciales incorrectas) no cierra nada.
        if (sentToken && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await session.ClearAsync();
        }

        return response;
    }
}
