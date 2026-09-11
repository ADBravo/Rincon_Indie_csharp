using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using Xunit;

namespace RinconIndie.Api.IntegrationTests.Endpoints;

public class IaEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public IaEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record LoginResponse(string Token);
    private sealed record AnswerResponse(bool Success, string Result);

    private async Task<string> RegisterAndLoginAsync(string email)
    {
        await _client.PostAsJsonAsync("/api/user/register", new
        {
            username = "GamerPro123",
            email,
            firstName = "Juan",
            lastName = "Pérez",
            birthDate = "1990-05-15",
            favoriteGenre = "Aventura",
            password = "MiClaveSegura123",
        });

        var loginResponse = await _client.PostAsJsonAsync("/api/user/login", new { email, password = "MiClaveSegura123" });
        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.Token;
    }

    [Fact]
    public async Task Answer_WithoutToken_ShouldReturn401()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/ia/answer", new { query = "¿Qué juegos recomiendas?" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Answer_WithValidQuery_ShouldReturn200WithResult()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("ia-valida@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.PostAsJsonAsync("/api/ia/answer", new { query = "¿Qué juegos indie recomiendas?" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<AnswerResponse>();
        body!.Success.Should().BeTrue();
        body.Result.Should().NotBeNullOrEmpty();

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task Answer_WithEmptyQuery_ShouldReturn400()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("ia-vacia@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.PostAsJsonAsync("/api/ia/answer", new { query = "" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        _client.DefaultRequestHeaders.Authorization = null;
    }
}