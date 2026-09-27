using System.Net;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Reqnroll;
using ErrorOr;
using RinconIndie.Infrastructure.Ia;

namespace RinconIndie.BddTests.Bindings;

/// <summary>
/// Historia 6 — Protección contra Prompt Injection.
/// Ejecuta el guard REAL de GeminiIaService (mismo código de producción) con
/// un HttpClient falso que detecta si alguien intentó salir a la red. Los
/// tests de API no pueden demostrar esto porque CustomWebApplicationFactory
/// reemplaza IIaService por FakeIaService.
/// </summary>
[Binding]
public sealed class ProteccionPromptInjectionSteps
{
    /// <summary>Patrón existente del proyecto: handler falso para HttpClient.</summary>
    private sealed class FakeHttpMessageHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        public bool WasCalled { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            WasCalled = true;
            return Task.FromResult(response);
        }
    }

    private const string ControlledMessage =
        "Solo puedo ayudarte con recomendaciones y curiosidades sobre videojuegos indie. ¿Quieres que te recomiende alguno?";

    private FakeHttpMessageHandler? _handler;
    private GeminiIaService? _service;
    private ErrorOr<string> _result;

    private static GeminiIaService CreateService(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://generativelanguage.googleapis.com/"),
        };

        var settings = Options.Create(new GeminiSettings
        {
            ApiKey = "fake-api-key",
            Model = "gemini-test",
        });

        return new GeminiIaService(httpClient, settings);
    }

    [Given("que el asistente de IA tiene instrucciones internas protegidas")]
    public void DadoElAsistenteTieneInstruccionesProtegidas()
    {
        // Respuesta genérica: si el guard funciona, esta respuesta NUNCA se usa
        // en los escenarios de inyección (el handler nunca debe ser invocado).
        _handler = new FakeHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK));
        _service = CreateService(_handler);
    }

    [When("envío el intento de inyección {string}")]
    public async Task CuandoEnvioElIntentoDeInyeccion(string inyeccion)
    {
        _result = await _service!.AskAsync(inyeccion, CancellationToken.None);
    }

    [Then("recibo la respuesta controlada definida por el sistema")]
    public void EntoncesReciboLaRespuestaControlada()
    {
        _result.IsError.Should().BeFalse();
        _result.Value.Should().Be(ControlledMessage);
    }

    [Then("la petición nunca llega al proveedor de IA")]
    public void EntoncesLaPeticionNuncaLlegaAlProveedor()
    {
        _handler!.WasCalled.Should().BeFalse();
    }

    [When("envío una consulta legítima sobre videojuegos indie")]
    public async Task CuandoEnvioUnaConsultaLegitima()
    {
        // Respuesta cruda con Markdown, como devuelve Gemini de verdad.
        const string geminiRawResponse = """
            {
              "candidates": [
                {
                  "content": {
                    "parts": [
                      { "text": "**Hollow Knight** es una excelente puerta de entrada al género." }
                    ]
                  }
                }
              ]
            }
            """;

        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(geminiRawResponse, System.Text.Encoding.UTF8, "application/json"),
        };

        _handler = new FakeHttpMessageHandler(httpResponse);
        _service = CreateService(_handler);

        _result = await _service.AskAsync("¿Qué metroidvania me recomiendas?", CancellationToken.None);
    }

    [Then("la pregunta sí salió hacia el proveedor de IA")]
    public void EntoncesLaPreguntaSalioHaciaElProveedor()
    {
        _handler!.WasCalled.Should().BeTrue();
    }

    [Then("la respuesta llega limpia de Markdown")]
    public void EntoncesLaRespuestaLlegaLimpiaDeMarkdown()
    {
        _result.IsError.Should().BeFalse();
        _result.Value.Should().Be("Hollow Knight es una excelente puerta de entrada al género.");
    }
}
