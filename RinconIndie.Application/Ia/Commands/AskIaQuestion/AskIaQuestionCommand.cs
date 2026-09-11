using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Ia.Commands.AskIaQuestion;

public sealed record AskIaQuestionCommand(string Query) : IRequest<ErrorOr<string>>;