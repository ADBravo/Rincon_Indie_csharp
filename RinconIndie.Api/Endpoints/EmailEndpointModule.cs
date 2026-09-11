using RinconIndie.Application.Common.Errors;
using RinconIndie.Application.Emails.Commands.NotifyUser;
using RinconIndie.Application.Emails.Commands.SendContactEmail;
using ErrorOr;
using MediatR;

namespace RinconIndie.Api.Endpoints;

public sealed class EmailEndpointModule : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/email").WithTags("Email");

        group.MapPost("/send", async (
            SendContactEmailCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            ErrorOr<Success> result = await sender.Send(command, ct);

            return result.Match(
                _ => Results.Ok(new { message = "Correo enviado con éxito" }),
                errors => Problem(errors));
        }).RequireRateLimiting("email");

        group.MapPost("/notify", async (
            NotifyUserCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            ErrorOr<Success> result = await sender.Send(command, ct);

            return result.Match(
                _ => Results.Ok(new { message = "Correo enviado correctamente" }),
                errors => Problem(errors));
        }).RequireRateLimiting("email");
    }

    private static IResult Problem(List<Error> errors) => Results.Problem(
        statusCode: errors[0].Type.ToStatusCode(),
        title: errors[0].Description);
}