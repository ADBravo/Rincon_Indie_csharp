using System.Security.Claims;
using RinconIndie.Application.Comments;
using RinconIndie.Application.Comments.Commands.CreateComment;
using RinconIndie.Application.Comments.Queries.GetAllComments;
using RinconIndie.Application.Comments.Queries.GetCommentCount;
using RinconIndie.Application.Common.Errors;
using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Api.Endpoints;

public sealed class CommentEndpointModule : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/comment").WithTags("Comment");

        group.MapPost("/post", async (
            HttpRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!request.HasFormContentType)
            {
                return Results.BadRequest(new { message = "Se esperaba multipart/form-data" });
            }

            var form = await request.ReadFormAsync(ct);
            var text = form["text"].ToString();

            ImageUpload? imageUpload = null;
            var file = form.Files.GetFile("image");
            if (file is not null)
            {
                imageUpload = new ImageUpload(
                    file.OpenReadStream(),
                    file.FileName,
                    file.ContentType,
                    file.Length);
            }

            var userId = GetUserId(user);
            var command = new CreateCommentCommand(text, userId, imageUpload);

            ErrorOr<CommentResult> result = await sender.Send(command, ct);

            return result.Match(
                value => Results.Created($"/api/comment/{value.Id}", new { success = true, comment = value }),
                errors => Problem(errors));
        }).RequireAuthorization().RequireRateLimiting("comment");;

        group.MapGet("/getAll", async (ISender sender, CancellationToken ct) =>
        {
            ErrorOr<List<CommentResult>> result = await sender.Send(new GetAllCommentsQuery(), ct);

            return result.Match(
                comments => Results.Ok(new { success = true, comments }),
                errors => Problem(errors));
        }).RequireAuthorization();

        group.MapGet("/count", async (ISender sender, CancellationToken ct) =>
        {
            ErrorOr<int> result = await sender.Send(new GetCommentCountQuery(), ct);

            return result.Match(
                count => Results.Ok(new { success = true, totalComments = count }),
                errors => Problem(errors));
        }).RequireAuthorization();
    }

    private static string GetUserId(ClaimsPrincipal user) =>
    user.FindFirstValue("userId")!;

    private static IResult Problem(List<Error> errors) => Results.Problem(
        statusCode: errors[0].Type.ToStatusCode(),
        title: errors[0].Description);
}