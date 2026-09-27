using RinconIndie.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace RinconIndie.Infrastructure.Email;

public sealed class MailKitEmailService(IOptions<EmailSettings> emailOptions) : IEmailService
{
    private readonly EmailSettings _settings = emailOptions.Value;

    public async Task SendContactMessageAsync(
        string name,
        string email,
        string subject,
        string message,
        CancellationToken cancellationToken)
    {
        var mail = new MimeMessage();
        mail.From.Add(new MailboxAddress(name, _settings.User));
        mail.ReplyTo.Add(new MailboxAddress(name, email));
        mail.To.Add(MailboxAddress.Parse(_settings.User));
        mail.Subject = $"Contacto: {subject}";

        mail.Body = new TextPart("plain")
        {
            Text = $"""
                Has recibido un nuevo mensaje desde el formulario de contacto:

                Nombre: {name}
                Correo: {email}
                Asunto: {subject}

                Mensaje:
                {message}
                """,
        };

        await SendAsync(mail, cancellationToken);
    }

    public async Task SendWelcomeEmailAsync(string email, CancellationToken cancellationToken)
    {
        var mail = new MimeMessage();
        mail.From.Add(new MailboxAddress("El Rincón Indie", _settings.User));
        mail.To.Add(MailboxAddress.Parse(email));
        mail.Subject = "🎮 ¡Gracias por unirte a El Rincón Indie! 👾✨";

        mail.Body = new TextPart("plain")
        {
            Text = """
                🎉 ¡Bienvenido a El Rincón Indie! 🎮🕹️🌟

                Gracias por suscribirte a este rincón donde los videojuegos independientes son los protagonistas 💡🔥

                Aquí celebramos lo creativo, lo diferente y lo hecho con pasión 💖🎨.

                Nos vemos entre mundos pixelados. ¡Que empiece la aventura! 🧠💥

                - El equipo de El Rincón Indie 🎧🎮
                """,
        };

        await SendAsync(mail, cancellationToken);
    }

    private async Task SendAsync(MimeMessage mail, CancellationToken cancellationToken)
    {
        using var client = new SmtpClient();
        await client.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect, cancellationToken);
        await client.AuthenticateAsync(_settings.User, _settings.Password, cancellationToken);
        await client.SendAsync(mail, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}