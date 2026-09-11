using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Emails.Commands.NotifyUser;

public sealed record NotifyUserCommand(string Email) : IRequest<ErrorOr<Success>>;