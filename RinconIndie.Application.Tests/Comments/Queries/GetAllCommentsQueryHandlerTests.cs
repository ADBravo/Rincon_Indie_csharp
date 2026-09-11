using FluentAssertions;
using Moq;
using RinconIndie.Application.Comments.Queries.GetAllComments;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Comments;
using RinconIndie.Domain.Users;
using Xunit;

namespace RinconIndie.Application.Tests.Comments.Queries;

public class GetAllCommentsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnAllCommentsMappedWithUser()
    {
        // Arrange
        var user = User.Register(
            "GamerPro123", "usuario@example.com", "Juan", "Pérez",
            new DateTime(1990, 5, 15), "Aventura", "hashed-password");
        user.AssignId("user-id-123");

        var comments = new List<Comment>
        {
            Comment.Restore("comment-1", "Primer comentario", null, DateTime.UtcNow, user.Id, user),
            Comment.Restore("comment-2", "Segundo comentario", "/uploads/foto.jpg", DateTime.UtcNow, user.Id, user),
        };

        var commentRepositoryMock = new Mock<ICommentRepository>();
        commentRepositoryMock
            .Setup(r => r.GetAllWithUserAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(comments);

        var handler = new GetAllCommentsQueryHandler(commentRepositoryMock.Object);

        // Act
        var result = await handler.Handle(new GetAllCommentsQuery(), CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().HaveCount(2);
        result.Value[0].Text.Should().Be("Primer comentario");
        result.Value[0].User.Username.Should().Be("GamerPro123");
        result.Value[1].ImageUrl.Should().Be("/uploads/foto.jpg");
    }

    [Fact]
    public async Task Handle_WhenNoCommentsExist_ShouldReturnEmptyList()
    {
        // Arrange
        var commentRepositoryMock = new Mock<ICommentRepository>();
        commentRepositoryMock
            .Setup(r => r.GetAllWithUserAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new GetAllCommentsQueryHandler(commentRepositoryMock.Object);

        // Act
        var result = await handler.Handle(new GetAllCommentsQuery(), CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
    }
}