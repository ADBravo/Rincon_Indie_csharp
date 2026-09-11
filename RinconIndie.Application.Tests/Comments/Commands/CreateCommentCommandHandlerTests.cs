using ErrorOr;
using FluentAssertions;
using Moq;
using RinconIndie.Application.Comments.Commands.CreateComment;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Comments;
using RinconIndie.Domain.Users;
using Xunit;

namespace RinconIndie.Application.Tests.Comments.Commands;

public class CreateCommentCommandHandlerTests
{
    private readonly Mock<ICommentRepository> _commentRepositoryMock = new();
    private readonly Mock<IFileStorageService> _fileStorageServiceMock = new();
    private readonly CreateCommentCommandHandler _handler;

    public CreateCommentCommandHandlerTests()
    {
        _handler = new CreateCommentCommandHandler(
            _commentRepositoryMock.Object,
            _fileStorageServiceMock.Object);
    }

    private static User CreateTestUser()
    {
        var user = User.Register(
            "GamerPro123",
            "usuario@example.com",
            "Juan",
            "Pérez",
            new DateTime(1990, 5, 15),
            "Aventura",
            "hashed-password");

        user.AssignId("user-id-123");
        return user;
    }

    private void SetupRepositoryToReturnComment(string? imageUrl, User user)
    {
        _commentRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Comment>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Comment comment, CancellationToken _) =>
            {
                comment.AssignId("comment-id-123");
                return comment;
            });

        _commentRepositoryMock
            .Setup(r => r.GetByIdWithUserAsync("comment-id-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Comment.Restore(
                "comment-id-123",
                "Este es mi comentario",
                imageUrl,
                DateTime.UtcNow,
                user.Id,
                user));
    }

    [Fact]
    public async Task Handle_WithoutImage_ShouldCreateCommentSuccessfully()
    {
        // Arrange
        var user = CreateTestUser();
        var command = new CreateCommentCommand("Este es mi comentario", user.Id, Image: null);

        _fileStorageServiceMock
            .Setup(f => f.SaveImageAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);

        SetupRepositoryToReturnComment(imageUrl: null, user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.ImageUrl.Should().BeNull();
        result.Value.User.Username.Should().Be(user.Username);
    }

    [Fact]
    public async Task Handle_WithValidImage_ShouldCreateCommentWithImageUrl()
    {
        // Arrange
        var user = CreateTestUser();
        using var stream = new MemoryStream();
        var image = new ImageUpload(stream, "foto.jpg", "image/jpeg", 1024);
        var command = new CreateCommentCommand("Con imagen", user.Id, image);

        _fileStorageServiceMock
            .Setup(f => f.SaveImageAsync(image, It.IsAny<CancellationToken>()))
            .ReturnsAsync("/uploads/123-foto.jpg");

        SetupRepositoryToReturnComment(imageUrl: "/uploads/123-foto.jpg", user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.ImageUrl.Should().Be("/uploads/123-foto.jpg");
    }

    [Fact]
    public async Task Handle_WhenImageIsInvalid_ShouldReturnValidationErrorWithoutCreatingComment()
    {
        // Arrange
        using var stream = new MemoryStream();
        var image = new ImageUpload(stream, "archivo.exe", "application/octet-stream", 1024);
        var command = new CreateCommentCommand("Con imagen inválida", "user-id-123", image);

        _fileStorageServiceMock
            .Setup(f => f.SaveImageAsync(image, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Error.Validation(description: "Solo se permiten imágenes JPG, JPEG y PNG"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.Validation);

        _commentRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Comment>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}