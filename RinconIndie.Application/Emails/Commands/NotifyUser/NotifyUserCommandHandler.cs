using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Emails.Commands.NotifyUser;

public sealed class NotifyUserCommandHandler(IEmailService emailService)
    : IRequestHandler<NotifyUserCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        NotifyUserCommand request,
        CancellationToken cancellationToken)
    {
        await emailService.SendWelcomeEmailAsync(request.Email, cancellationToken);

        return Result.Success;
    }
}