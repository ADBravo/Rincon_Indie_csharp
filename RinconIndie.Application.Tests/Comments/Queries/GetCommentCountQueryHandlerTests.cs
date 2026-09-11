using FluentAssertions;
using Moq;
using RinconIndie.Application.Comments.Queries.GetCommentCount;
using RinconIndie.Application.Common.Interfaces;
using Xunit;

namespace RinconIndie.Application.Tests.Comments.Queries;

public class GetCommentCountQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnCountFromRepository()
    {
        // Arrange
        var commentRepositoryMock = new Mock<ICommentRepository>();
        commentRepositoryMock
            .Setup(r => r.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(42);

        var handler = new GetCommentCountQueryHandler(commentRepositoryMock.Object);

        // Act
        var result = await handler.Handle(new GetCommentCountQuery(), CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().Be(42);
    }
}