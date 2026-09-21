using System.Net.Http.Json;
using RinconIndie.Web.Models;

namespace RinconIndie.Web.Services;

/// <summary>Login, registro y cierre de sesión. Equivale a las funciones de AuthContext.jsx.</summary>
public class AuthService(HttpClient http, SessionState session)
{
    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        try
        {
            var response = await http.PostAsJsonAsync("api/user/login", new LoginRequest(email, password));
            if (!response.IsSuccessStatusCode)
            {
                return new AuthResult(false, await ApiErrors.ReadAsync(response, "Error al iniciar sesión"));
            }

            var data = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (data is null || string.IsNullOrEmpty(data.Token) || data.User is null)
            {
                return new AuthResult(false, "Respuesta inesperada del servidor.");
            }

            await session.SetAsync(data.Token, data.User);
            return new AuthResult(true);
        }
        catch (HttpRequestException)
        {
            return new AuthResult(false, "No se pudo conectar con el servidor.");
        }
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await http.PostAsJsonAsync("api/user/register", request);
            if (!response.IsSuccessStatusCode)
            {
                return new AuthResult(false, await ApiErrors.ReadAsync(response, "Error al registrarse"));
            }
        }
        catch (HttpRequestException)
        {
            return new AuthResult(false, "No se pudo conectar con el servidor.");
        }

        // El registro no devuelve token: se inicia sesión automáticamente con las mismas credenciales.
        return await LoginAsync(request.Email, request.Password);
    }

    public Task LogoutAsync() => session.ClearAsync();
}
