using RinconIndie.Application.Common.Errors;
using RinconIndie.Application.Visits.Commands.IncrementVisit;
using RinconIndie.Application.Visits.Queries.GetVisitCount;
using ErrorOr;
using MediatR;

namespace RinconIndie.Api.Endpoints;

public sealed class VisitEndpointModule : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/visit").WithTags("Visit");

        group.MapGet("/increment", async (ISender sender, CancellationToken ct) =>
        {
            ErrorOr<int> result = await sender.Send(new IncrementVisitCommand(), ct);

            return result.Match(
                count => Results.Ok(new { visits = count }),
                errors => Results.Problem(
                    statusCode: errors[0].Type.ToStatusCode(),
                    title: errors[0].Description));
        });

        group.MapGet("/count", async (ISender sender, CancellationToken ct) =>
        {
            ErrorOr<int> result = await sender.Send(new GetVisitCountQuery(), ct);

            return result.Match(
                count => Results.Ok(new { visits = count }),
                errors => Results.Problem(
                    statusCode: errors[0].Type.ToStatusCode(),
                    title: errors[0].Description));
        });
    }
}