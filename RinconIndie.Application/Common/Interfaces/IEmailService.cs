namespace RinconIndie.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendContactMessageAsync(
        string name,
        string email,
        string subject,
        string message,
        CancellationToken cancellationToken);

    Task SendWelcomeEmailAsync(string email, CancellationToken cancellationToken);
}