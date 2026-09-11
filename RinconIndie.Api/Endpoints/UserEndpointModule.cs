using System.Security.Claims;
using RinconIndie.Application.Common.Errors;
using RinconIndie.Application.Users.Commands.LoginUser;
using RinconIndie.Application.Users.Commands.RegisterUser;
using RinconIndie.Application.Users.Commands.UpdateUserProfile;
using RinconIndie.Application.Users.Queries.GetUserCount;
using RinconIndie.Application.Users.Queries.GetUserProfile;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RinconIndie.Api.Endpoints;

public sealed class UserEndpointModule : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/user").WithTags("User");

        group.MapPost("/register", async (
            [FromBody] RegisterUserCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            ErrorOr<RegisterUserResult> result = await sender.Send(command, ct);

            return result.Match(
                value => Results.Created($"/api/user/{value.Id}", new { user = value }),
                errors => Problem(errors));
        }).RequireRateLimiting("auth");

        group.MapPost("/login", async (
            [FromBody] LoginUserCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            ErrorOr<LoginUserResult> result = await sender.Send(command, ct);

            return result.Match(
                value => Results.Ok(new
                {
                    token = value.Token,
                    user = new { id = value.Id, username = value.Username, email = value.Email },
                }),
                errors => Problem(errors));
        }).RequireRateLimiting("auth");

        group.MapGet("/profile", async (ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            var userId = GetUserId(user);

            ErrorOr<UserProfileResult> result = await sender.Send(new GetUserProfileQuery(userId), ct);

            return result.Match(
                value => Results.Ok(new { profile = value }),
                errors => Problem(errors));
        }).RequireAuthorization();

        group.MapPut("/profile", async (
            [FromBody] UpdateProfileRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var userId = GetUserId(user);

            var command = new UpdateUserProfileCommand(
                userId,
                request.Username,
                request.FirstName,
                request.LastName,
                request.BirthDate,
                request.FavoriteGenre);

            ErrorOr<UpdateUserProfileResult> result = await sender.Send(command, ct);

            return result.Match(
                value => Results.Ok(new { user = value }),
                errors => Problem(errors));
        }).RequireAuthorization();

        group.MapGet("/count", async (ISender sender, CancellationToken ct) =>
        {
            ErrorOr<int> result = await sender.Send(new GetUserCountQuery(), ct);

            return result.Match(
                count => Results.Ok(new { success = true, totalUsers = count }),
                errors => Problem(errors));
        }).RequireAuthorization();
    }

    private static string GetUserId(ClaimsPrincipal user) =>
    user.FindFirstValue("userId")!;

    private static IResult Problem(List<Error> errors) => Results.Problem(
        statusCode: errors[0].Type.ToStatusCode(),
        title: errors[0].Description);
}

public sealed record UpdateProfileRequest(
    string? Username,
    string? FirstName,
    string? LastName,
    DateTime? BirthDate,
    string? FavoriteGenre);