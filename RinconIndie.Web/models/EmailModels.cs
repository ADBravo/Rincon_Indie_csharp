namespace RinconIndie.Web.Models;

/// <summary>POST /api/email/notify (suscripción al newsletter)</summary>
public record NotifyRequest(string Email);

/// <summary>POST /api/email/send (formulario de contacto)</summary>
public record SendContactRequest(string Name, string Email, string Subject, string Message);

/// <summary>Respuesta de los endpoints de correo: { "message": "..." }</summary>
public record MessageResponse(string? Message);
