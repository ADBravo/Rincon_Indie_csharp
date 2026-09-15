using System.Net.Http.Json;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure;

/// <summary>
/// Helper compartido para obtener un token JWT real en los tests usando el
/// flujo propio del API: register → login → token. No hace bypass de seguridad.
/// </summary>
public static class TestAuthHelper
{
    public const string TestPassword = "MiClaveSegura123";

    public static async Task<string> RegisterAndLoginAsync(HttpClient client, string email)
    {
        await client.PostAsJsonAsync("/api/user/register", new
        {
            username = "GamerPro123",
            email,
            firstName = "Juan",
            lastName = "Pérez",
            birthDate = "1990-05-15",
            favoriteGenre = "Aventura",
            password = TestPassword,
        });

        var loginResponse = await client.PostAsJsonAsync("/api/user/login", new
        {
            email,
            password = TestPassword,
        });

        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.Token;
    }

    public sealed record LoginResponse(string Token);
}
