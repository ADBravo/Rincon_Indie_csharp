using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Reqnroll;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

namespace RinconIndie.BddTests.Bindings;

/// <summary>
/// Historia 5 — Formulario de contacto.
/// La operación se acepta Y la aplicación realmente intentó enviar el correo.
/// La verificación busca el email único del escenario en el registro
/// process-wide del fake (ContactEmailsSent) en lugar de comparar contadores
/// de instancia: bajo ejecución paralela, el host que atiende la petición
/// puede no ser el mismo que el test observa vía factory.Services (causa del
/// fallo intermitente original, 1 de cada ~13 ejecuciones).
/// </summary>
[Binding]
public sealed class FormularioContactoSteps(CustomWebApplicationFactory factory)
{
    // Email único por escenario: si xUnit ejecuta escenarios en paralelo, cada
    // uno deja su propia marca inconfundible en el registro global del fake.
    private readonly string _email = $"bdd-contacto-{Guid.NewGuid():N}@example.com";

    private readonly HttpClient _client = factory.CreateClient();

    private HttpResponseMessage? _response;

    [Given("que el servicio de correo no ha enviado nada")]
    public void DadoElServicioNoHaEnviadoNada()
    {
        // El registro es global al proceso; un escenario limpio simplemente no
        // ha dejado aún su marca (su email único aún no existe en él).
    }

    [When("envío el formulario de contacto con datos válidos")]
    public async Task CuandoEnvioElFormularioDeContacto()
    {
        _response = await _client.PostAsJsonAsync("/api/email/send", new
        {
            name = "Visita BDD",
            email = _email,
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
        lock (FakeEmailService.ContactEmailsSent)
        {
            FakeEmailService.ContactEmailsSent
                .Should().Contain(_email,
                    "la aplicación debe haber intentado enviar el correo del escenario");
        }
    }
}
