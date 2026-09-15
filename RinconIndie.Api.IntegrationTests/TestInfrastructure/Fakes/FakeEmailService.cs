using RinconIndie.Application.Common.Interfaces;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

/// <summary>
/// No envía nada de verdad — solo simula éxito y registra cuántas veces se
/// le invocó, para que los tests puedan comprobar que la app intentó enviar
/// el correo sin enviar uno real.
/// </summary>
public sealed class FakeEmailService : IEmailService
{
    public int ContactMessagesSent { get; private set; }
    public int WelcomeEmailsSent { get; private set; }

    public Task SendContactMessageAsync(string name, string email, string subject, string message, CancellationToken cancellationToken)
    {
        ContactMessagesSent++;
        return Task.CompletedTask;
    }

    public Task SendWelcomeEmailAsync(string email, CancellationToken cancellationToken)
    {
        WelcomeEmailsSent++;
        return Task.CompletedTask;
    }
}