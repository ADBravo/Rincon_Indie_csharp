using FluentValidation;

namespace RinconIndie.Application.Ia.Commands.AskIaQuestion;

public sealed class AskIaQuestionCommandValidator : AbstractValidator<AskIaQuestionCommand>
{
    public AskIaQuestionCommandValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty()
            .WithMessage("No se proporcionó ninguna acción.");
    }
}