using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Users.Queries.GetUserCount;
using Xunit;

namespace RinconIndie.Application.Tests.Users.Queries;

public class GetUserCountQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnCountFromRepository()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        userRepositoryMock
            .Setup(r => r.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(15200);

        var handler = new GetUserCountQueryHandler(userRepositoryMock.Object);

        // Act
        var result = await handler.Handle(new GetUserCountQuery(), CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().Be(15200);
    }
}