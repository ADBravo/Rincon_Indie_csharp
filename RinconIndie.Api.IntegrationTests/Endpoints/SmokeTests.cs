using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.Api.IntegrationTests.Endpoints;

/// <summary>
/// Pruebas de humo: verifican que lo fundamental del API está correctamente
/// ensamblado (routing, autenticación, capa de datos a través de los fakes).
/// Son pocas, rápidas y superficiales a propósito: si algo de esto falla,
/// no tiene sentido ejecutar el resto de la suite.
///
/// No dependen de Firestore real, no envían correos ni realizan llamadas a IA:
/// usan la CustomWebApplicationFactory con los Fakes de siempre.
/// Ejecutarlas solas: dotnet test --filter Category=Smoke
/// </summary>
[Trait("Category", "Smoke")]
public class SmokeTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public SmokeTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record HealthResponse(string Status, string Database, int TotalUsers);
    private sealed record CountResponse(bool Success, int TotalUsers);

    [Fact]
    public async Task Health_ShouldReturn200AndConfirmDataLayerResponds()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert — la app arrancó y la capa de datos (fake en Testing)
        // respondió a través de la abstracción del repositorio.
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<HealthResponse>();
        body!.Status.Should().Be("Healthy");
        body.Database.Should().Be("Responsive");
    }

    [Fact]
    public async Task Root_ShouldReturn404()
    {
        // El API no define endpoint raíz: este test documenta el comportamiento
        // real. Si algún día se agrega GET /, este test debe actualizarse.
        // Act
        var response = await _client.GetAsync("/");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task VisitCount_ShouldRespond200()
    {
        // Act — ruta anónima de solo lectura contra FakeVisitRepository.
        var response = await _client.GetAsync("/api/visit/count");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UserCount_WithRealAuthFlow_ShouldRespond200()
    {
        // Arrange — flujo real: register → login → token. Sin bypass.
        var token = await TestAuthHelper.RegisterAndLoginAsync(_client, "smoke-user@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/count");

        // Assert — autenticación + autorización + endpoint + capa de datos.
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task CommentCount_WithRealAuthFlow_ShouldRespond200()
    {
        // Arrange
        var token = await TestAuthHelper.RegisterAndLoginAsync(_client, "smoke-comment@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/comment/count");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task IaAnswer_WithoutToken_ShouldReturn401()
    {
        // Act — sin token: comprueba routing + autenticación conectada,
        // sin provocar ninguna llamada real al proveedor de IA.
        var response = await _client.PostAsJsonAsync("/api/ia/answer", new { query = "smoke" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task EmailSend_WithInvalidPayload_ShouldReturn400()
    {
        // Los endpoints de email no requieren autenticación, así que una
        // petición válida llegaría al servicio de correo. Un payload inválido
        // es rechazado por el validador ANTES de invocarlo: comprueba routing,
        // validación y middleware sin enviar ningún correo (en Testing además
        // el servicio es FakeEmailService, que no envía nada).
        // Act
        var response = await _client.PostAsJsonAsync("/api/email/send", new
        {
            name = "Juan Pérez",
            email = "correo-invalido",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
