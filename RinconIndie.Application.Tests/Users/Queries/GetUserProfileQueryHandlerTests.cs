using ErrorOr;
using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Users.Queries.GetUserProfile;
using RinconIndie.Domain.Users;
using Xunit;

namespace RinconIndie.Application.Tests.Users.Queries;

public class GetUserProfileQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly GetUserProfileQueryHandler _handler;

    public GetUserProfileQueryHandlerTests()
    {
        _handler = new GetUserProfileQueryHandler(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserExists_ShouldReturnProfile()
    {
        // Arrange
        var user = User.Register(
            "GamerPro123", "usuario@example.com", "Juan", "Pérez",
            new DateTime(1990, 5, 15), "Aventura", "hashed-password");
        user.AssignId("user-id-123");

        _userRepositoryMock
            .Setup(r => r.GetByIdAsync("user-id-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(new GetUserProfileQuery("user-id-123"), CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be("user-id-123");
        result.Value.Username.Should().Be("GamerPro123");
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldReturnNotFoundError()
    {
        // Arrange
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync("no-existe", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(new GetUserProfileQuery("no-existe"), CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);
    }
}