using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.Api.IntegrationTests.Acceptance;

/// <summary>
/// Historia: Recomendación mediante IA.
/// Como lector, quiero solicitar recomendaciones de videojuegos indie para
/// recibir una respuesta útil.
///
/// Se ejecuta contra FakeIaService (no llama a Gemini, cero costes): lo que
/// se demuestra es el contrato completo del endpoint — autenticación,
/// routing, invocación del servicio de IA y respuesta utilizable.
/// </summary>
[Trait("Category", "Acceptance")]
public class IaAcceptanceTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public IaAcceptanceTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record AnswerResponse(bool Success, string Result);

    [Fact]
    public async Task AuthenticatedReader_CanRequestIndieGameRecommendation_AndReceiveAUsableAnswer()
    {
        // Given — soy un lector autenticado
        var token = await TestAuthHelper.RegisterAndLoginAsync(_client, "acceptance-ia@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // When — solicito una recomendación válida
        var response = await _client.PostAsJsonAsync("/api/ia/answer", new
        {
            query = "¿Qué videojuegos indie me recomiendas para empezar el mes?",
        });

        // Then — la operación tiene éxito
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // And — la respuesta de IA no es null ni vacía
        var body = await response.Content.ReadFromJsonAsync<AnswerResponse>();
        body!.Success.Should().BeTrue();
        body.Result.Should().NotBeNullOrWhiteSpace();

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
