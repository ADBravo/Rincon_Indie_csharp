using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Queries.GetUserProfile;

public sealed record GetUserProfileQuery(string UserId) : IRequest<ErrorOr<UserProfileResult>>;

public sealed record UserProfileResult(
    string Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    DateTime BirthDate,
    string FavoriteGenre);