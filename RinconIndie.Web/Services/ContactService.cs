using System.Net.Http.Json;
using RinconIndie.Web.Models;

namespace RinconIndie.Web.Services;

public record ContactResult(bool Success, string? Message = null);

/// <summary>Envía el formulario de contacto (POST /api/email/send).</summary>
public class ContactService(HttpClient http)
{
    private const string GenericError = "No se pudo enviar el mensaje. Inténtalo de nuevo más tarde.";

    public async Task<ContactResult> SendAsync(SendContactRequest request)
    {
        try
        {
            var response = await http.PostAsJsonAsync("api/email/send", request);
            return response.IsSuccessStatusCode
                ? new ContactResult(true)
                : new ContactResult(false, await ApiErrors.ReadAsync(response, GenericError));
        }
        catch (HttpRequestException)
        {
            return new ContactResult(false, "No se pudo conectar con el servidor.");
        }
    }
}
