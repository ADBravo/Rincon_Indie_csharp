using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Emails.Commands.SendContactEmail;

public sealed class SendContactEmailCommandHandler(IEmailService emailService)
    : IRequestHandler<SendContactEmailCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        SendContactEmailCommand request,
        CancellationToken cancellationToken)
    {
        await emailService.SendContactMessageAsync(
            request.Name,
            request.Email,
            request.Subject,
            request.Message,
            cancellationToken);

        return Result.Success;
    }
}