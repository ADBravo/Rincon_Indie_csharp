using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RinconIndie.Web.Models;

namespace RinconIndie.Web.Services;

public record IaResult(bool Success, string? Text = null, string? Message = null);

/// <summary>Le hace preguntas a la IA de videojuegos (POST /api/ia/answer).</summary>
public class IaService(HttpClient http)
{
    private const string GenericError = "Lo siento, hubo un error al procesar tu mensaje. Inténtalo de nuevo.";

    public async Task<IaResult> AskAsync(string query)
    {
        try
        {
            var response = await http.PostAsJsonAsync("api/ia/answer", new IaQuestionRequest(query));

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return new IaResult(false, Message: "Tu sesión no tiene permisos para acceder a esta función.");
            }

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                return new IaResult(false, Message: await ApiErrors.ReadAsync(response, GenericError));
            }

            if (!response.IsSuccessStatusCode)
            {
                return new IaResult(false, Message: GenericError);
            }

            var data = await response.Content.ReadFromJsonAsync<IaAnswerResponse>();
            return string.IsNullOrWhiteSpace(data?.Result)
                ? new IaResult(false, Message: GenericError)
                : new IaResult(true, data.Result);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        {
            return new IaResult(false, Message: GenericError);
        }
    }
}
