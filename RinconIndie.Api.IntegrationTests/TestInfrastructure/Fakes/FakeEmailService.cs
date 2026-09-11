using RinconIndie.Application.Common.Interfaces;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

/// <summary>No envía nada de verdad — solo simula éxito.</summary>
public sealed class FakeEmailService : IEmailService
{
    public Task SendContactMessageAsync(string name, string email, string subject, string message, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public Task SendWelcomeEmailAsync(string email, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}