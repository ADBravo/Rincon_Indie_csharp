using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RinconIndie.Web.Models;

namespace RinconIndie.Web.Services;

/// <summary>Convierte una respuesta de error de la API en un mensaje para mostrar en pantalla.</summary>
public static class ApiErrors
{
    public static async Task<string> ReadAsync(HttpResponseMessage response, string fallback)
    {
        // El Rate Limiting responde 429, normalmente sin cuerpo.
        if (response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            return "Demasiadas solicitudes. Espera un momento e inténtalo de nuevo.";
        }

        try
        {
            // La API usa Problem Details (RFC 9457): el mensaje viene en "title", no en "message".
            var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
            if (!string.IsNullOrWhiteSpace(problem?.Title))
            {
                return problem.Title;
            }
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            // El cuerpo no era JSON: se usa el mensaje por defecto.
        }

        return fallback;
    }
}
