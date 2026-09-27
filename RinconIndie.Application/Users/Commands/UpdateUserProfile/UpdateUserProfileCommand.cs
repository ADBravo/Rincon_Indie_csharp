using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Commands.UpdateUserProfile;

public sealed record UpdateUserProfileCommand(
    string UserId,
    string? Username,
    string? FirstName,
    string? LastName,
    DateTime? BirthDate,
    string? FavoriteGenre) : IRequest<ErrorOr<UpdateUserProfileResult>>;

public sealed record UpdateUserProfileResult(
    string Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    DateTime BirthDate,
    string FavoriteGenre);