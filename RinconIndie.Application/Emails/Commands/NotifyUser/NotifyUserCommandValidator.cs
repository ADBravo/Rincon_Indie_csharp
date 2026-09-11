using FluentValidation;

namespace RinconIndie.Application.Emails.Commands.NotifyUser;

public sealed class NotifyUserCommandValidator : AbstractValidator<NotifyUserCommand>
{
    public NotifyUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}