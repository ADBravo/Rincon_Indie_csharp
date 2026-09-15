using RinconIndie.Application.Users.Queries.GetUserCount;
using ErrorOr;
using MediatR;

namespace RinconIndie.Api.Endpoints;

public sealed class HealthEndpointModule : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/health", async (ISender sender, CancellationToken ct) =>
        {
            // Comprueba que la capa de datos responde a través de la abstracción
            // del repositorio (fake en Testing, Firestore en producción), no solo
            // que el proceso está vivo.
            ErrorOr<int> result = await sender.Send(new GetUserCountQuery(), ct);

            return result.Match(
                totalUsers => Results.Ok(new
                {
                    status = "Healthy",
                    database = "Responsive",
                    totalUsers,
                }),
                _ => Results.Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "La capa de datos no respondió"));
        }).WithTags("Health");
    }
}
