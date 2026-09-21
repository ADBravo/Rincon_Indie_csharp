using System.Net.Http.Json;
using System.Text.Json;

namespace RinconIndie.Web.Services;

/// <summary>
/// Cuenta la visita (como máximo una cada 5 minutos por navegador) y devuelve el total.
/// Equivale a la lógica de Stats.jsx.
/// </summary>
public class VisitService(HttpClient http, BrowserStorage storage)
{
    private const string LastVisitKey = "lastVisit";
    private const long FiveMinutesMs = 5 * 60 * 1000;

    private record VisitsResponse(int Visits);

    public async Task<int> RegisterVisitAndGetCountAsync()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        if (await ShouldCountVisitAsync(now))
        {
            try
            {
                var response = await http.GetAsync("api/visit/increment");
                if (response.IsSuccessStatusCode)
                {
                    await storage.SetStringAsync(LastVisitKey, now.ToString());
                }
            }
            catch (HttpRequestException)
            {
                // Si falla, simplemente no se cuenta esta visita.
            }
        }

        try
        {
            var data = await http.GetFromJsonAsync<VisitsResponse>("api/visit/count");
            return data?.Visits ?? 0;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        {
            return 0;
        }
    }

    private async Task<bool> ShouldCountVisitAsync(long now)
    {
        var last = await storage.GetStringAsync(LastVisitKey);
        return !long.TryParse(last, out var lastMs) || now - lastMs > FiveMinutesMs;
    }
}
