using ErrorOr;
using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Users.Commands.UpdateUserProfile;
using RinconIndie.Domain.Users;
using Xunit;

namespace RinconIndie.Application.Tests.Users.Commands;

public class UpdateUserProfileCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly UpdateUserProfileCommandHandler _handler;

    public UpdateUserProfileCommandHandlerTests()
    {
        _handler = new UpdateUserProfileCommandHandler(_userRepositoryMock.Object);
    }

    private static User CreateExistingUser()
    {
        var user = User.Register(
            "GamerPro123", "usuario@example.com", "Juan", "Pérez",
            new DateTime(1990, 5, 15), "Aventura", "hashed-password");
        user.AssignId("user-id-123");
        return user;
    }

    [Fact]
    public async Task Handle_WhenUserExists_ShouldUpdateOnlyProvidedFields()
    {
        // Arrange
        var user = CreateExistingUser();

        _userRepositoryMock
            .Setup(r => r.GetByIdAsync("user-id-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = new UpdateUserProfileCommand(
            "user-id-123",
            Username: "adrian_dev",
            FirstName: null,
            LastName: null,
            BirthDate: null,
            FavoriteGenre: "Thriller");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Username.Should().Be("adrian_dev");
        result.Value.FavoriteGenre.Should().Be("Thriller");
        result.Value.FirstName.Should().Be("Juan"); // no se tocó, sigue el original

        _userRepositoryMock.Verify(
            r => r.UpdateAsync(user, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldReturnNotFoundError()
    {
        // Arrange
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync("no-existe", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var command = new UpdateUserProfileCommand("no-existe", "nuevo", null, null, null, null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);

        _userRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}