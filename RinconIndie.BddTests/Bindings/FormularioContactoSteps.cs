using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;
using RinconIndie.Application.Common.Interfaces;

namespace RinconIndie.BddTests.Bindings;

/// <summary>
/// Historia 5 — Formulario de contacto.
/// La operación se acepta Y la aplicación realmente intentó enviar el correo:
/// se comprueba observando el contador de invocaciones de FakeEmailService
/// (en producción sería MailKit vía SMTP; aquí nunca sale un correo real).
/// </summary>
[Binding]
public sealed class FormularioContactoSteps(CustomWebApplicationFactory factory)
{
    private readonly CustomWebApplicationFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    private int _attemptsBefore;
    private HttpResponseMessage? _response;

    private FakeEmailService EmailFake =>
        (FakeEmailService)_factory.Services.GetRequiredService<IEmailService>();

    [Given("que el servicio de correo no ha enviado nada")]
    public void DadoElServicioNoHaEnviadoNada()
    {
        _attemptsBefore = EmailFake.ContactMessagesSent;
    }

    [When("envío el formulario de contacto con datos válidos")]
    public async Task CuandoEnvioElFormularioDeContacto()
    {
        _response = await _client.PostAsJsonAsync("/api/email/send", new
        {
            name = "Visita BDD",
            email = "visitante@example.com",
            subject = "Sugerencia para el blog",
            message = "Me encanta la sección de roguelikes, saludos.",
        });
    }

    [Then("la operación de contacto es aceptada")]
    public void EntoncesLaOperacionEsAceptada()
    {
        _response!.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Then("la aplicación realmente intentó enviar el correo")]
    public void EntoncesLaAplicacionIntentoEnviarElCorreo()
    {
        EmailFake.ContactMessagesSent.Should().Be(_attemptsBefore + 1);
    }
}
