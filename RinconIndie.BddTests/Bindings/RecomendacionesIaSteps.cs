using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Reqnroll;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.BddTests.Bindings;

/// <summary>
/// Historia 4 — Recomendación mediante IA.
/// Contrato completo del endpoint contra FakeIaService (sin llamar a Gemini):
/// autenticación → routing → servicio de IA → respuesta utilizable.
/// </summary>
[Binding]
public sealed class RecomendacionesIaSteps(CustomWebApplicationFactory factory)
{
    private const string Email = "bdd-ia@example.com";

    private readonly HttpClient _client = factory.CreateClient();

    private HttpResponseMessage? _response;
    private AnswerPayload? _body;

    private sealed record AnswerPayload(bool Success, string Result);

    [Given("soy un lector autenticado")]
    public async Task DadoSoyUnLectorAutenticado()
    {
        var token = await TestAuthHelper.RegisterAndLoginAsync(_client, Email);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    [When("solicito una recomendación de videojuegos indie")]
    public async Task CuandoSolicitoUnaRecomendacion()
    {
        _response = await _client.PostAsJsonAsync("/api/ia/answer", new
        {
            query = "¿Qué videojuegos indie me recomiendas para empezar el mes?",
        });

        _body = await _response.Content.ReadFromJsonAsync<AnswerPayload>();
    }

    [Then("la operación de IA tiene éxito")]
    public void EntoncesLaOperacionTieneExito()
    {
        _response!.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Then("la respuesta de IA no es null ni vacía")]
    public void EntoncesLaRespuestaNoEsVacia()
    {
        _body!.Success.Should().BeTrue();
        _body.Result.Should().NotBeNullOrWhiteSpace();
    }
}
