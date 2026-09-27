using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Emails.Commands.SendContactEmail;

public sealed record SendContactEmailCommand(
    string Name,
    string Email,
    string Subject,
    string Message) : IRequest<ErrorOr<Success>>;