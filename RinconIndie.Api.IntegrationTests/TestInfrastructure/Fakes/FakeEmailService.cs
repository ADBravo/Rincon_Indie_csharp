using RinconIndie.Application.Common.Interfaces;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

/// <summary>
/// No envía nada de verdad — solo simula éxito y registra cuántas veces se
/// le invocó, para que los tests puedan comprobar que la app intentó enviar
/// el correo sin enviar uno real.
/// </summary>
public sealed class FakeEmailService : IEmailService
{
    // Registro process-wide de los correos de contacto recibidos: los tests BDD
    // verifican el intento de envío buscando su email único aquí, en vez de
    // comparar contadores de instancia. Motivo: bajo ejecución paralela, el
    // host que atiende la petición puede no ser el mismo que el test observa
    // vía factory.Services (causa del fallo intermitente original).
    public static readonly List<string> ContactEmailsSent = new();

    // Los contadores de instancia se leen desde el hilo del test pero se
    // incrementan desde los hilos del servidor: Volatile.Read + Interlocked
    // garantizan visibilidad y atomicidad cross-thread.
    private int _contactMessagesSent;
    private int _welcomeEmailsSent;

    public int ContactMessagesSent => Volatile.Read(ref _contactMessagesSent);
    public int WelcomeEmailsSent => Volatile.Read(ref _welcomeEmailsSent);

    public Task SendContactMessageAsync(string name, string email, string subject, string message, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _contactMessagesSent);
        lock (ContactEmailsSent)
        {
            ContactEmailsSent.Add(email);
        }
        return Task.CompletedTask;
    }

    public Task SendWelcomeEmailAsync(string email, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _welcomeEmailsSent);
        return Task.CompletedTask;
    }
}