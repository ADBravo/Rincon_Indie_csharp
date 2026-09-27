using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Ia.Commands.AskIaQuestion;

public sealed class AskIaQuestionCommandHandler(IIaService iaService)
    : IRequestHandler<AskIaQuestionCommand, ErrorOr<string>>
{
    public async Task<ErrorOr<string>> Handle(
        AskIaQuestionCommand request,
        CancellationToken cancellationToken)
    {
        return await iaService.AskAsync(request.Query, cancellationToken);
    }
}