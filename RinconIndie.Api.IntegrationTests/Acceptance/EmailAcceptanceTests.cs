using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;
using RinconIndie.Application.Common.Interfaces;

namespace RinconIndie.Api.IntegrationTests.Acceptance;

/// <summary>
/// Historia: Formulario de contacto.
/// Como visitante, quiero enviar el formulario de contacto para poder
/// comunicarme con el blog.
///
/// NO se envía ningún correo real: el test comprueba que la aplicación
/// aceptó el formulario Y que realmente intentó enviarlo, observando el
/// contador de invocaciones de FakeEmailService.
/// </summary>
[Trait("Category", "Acceptance")]
public class EmailAcceptanceTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public EmailAcceptanceTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // La factory registra el fake como IEmailService (RemoveAll + AddSingleton),
    // así que se resuelve la abstracción y se convierte al tipo concreto.
    private FakeEmailService EmailFake =>
        (FakeEmailService)_factory.Services.GetRequiredService<IEmailService>();

    [Fact]
    public async Task Visitor_CanSubmitContactForm_AndTheApplicationAttemptsToSendTheEmail()
    {
        // Given — el servicio de correo no ha enviado nada
        var attemptsBefore = EmailFake.ContactMessagesSent;

        // When — envío el formulario de contacto con datos válidos
        var response = await _client.PostAsJsonAsync("/api/email/send", new
        {
            name = "Visita de Acceptance",
            email = "visitante@example.com",
            subject = "Sugerencia para el blog",
            message = "Me encanta la sección de roguelikes, saludos.",
        });

        // Then — la operación es aceptada
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // And — la aplicación realmente intentó enviar el correo
        // (una invocación más al servicio; en producción sería MailKit,
        // aquí es el fake que no envía nada)
        EmailFake.ContactMessagesSent.Should().Be(attemptsBefore + 1);
    }
}
