using RinconIndie.Application.Common.Errors;
using RinconIndie.Application.Ia.Commands.AskIaQuestion;
using ErrorOr;
using MediatR;

namespace RinconIndie.Api.Endpoints;

public sealed class IaEndpointModule : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/ia").WithTags("Ia");

        group.MapPost("/answer", async (
            AskIaQuestionCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            ErrorOr<string> result = await sender.Send(command, ct);

            return result.Match(
                answer => Results.Ok(new { success = true, result = answer }),
                errors => Problem(errors));
        }).RequireAuthorization().RequireRateLimiting("ia");
    }

    private static IResult Problem(List<Error> errors) => Results.Problem(
        statusCode: errors[0].Type.ToStatusCode(),
        title: errors[0].Description);
}