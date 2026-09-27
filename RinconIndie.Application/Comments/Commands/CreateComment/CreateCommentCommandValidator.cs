using FluentValidation;

namespace RinconIndie.Application.Comments.Commands.CreateComment;

public sealed class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
{
    public CreateCommentCommandValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .WithMessage("El comentario debe tener texto");
    }
}