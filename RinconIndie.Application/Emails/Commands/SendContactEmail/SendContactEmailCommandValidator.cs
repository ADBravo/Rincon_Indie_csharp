using FluentValidation;

namespace RinconIndie.Application.Emails.Commands.SendContactEmail;

public sealed class SendContactEmailCommandValidator : AbstractValidator<SendContactEmailCommand>
{
    public SendContactEmailCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Subject).NotEmpty();
        RuleFor(x => x.Message).NotEmpty();
    }
}