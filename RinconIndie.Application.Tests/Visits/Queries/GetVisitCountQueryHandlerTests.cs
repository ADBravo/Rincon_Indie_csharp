using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Visits.Queries.GetVisitCount;
using RinconIndie.Domain.Visits;
using Xunit;

namespace RinconIndie.Application.Tests.Visits.Queries;

public class GetVisitCountQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnCurrentCountWithoutIncrementing()
    {
        // Arrange
        var visit = Visit.Restore(count: 42);

        var visitRepositoryMock = new Mock<IVisitRepository>();
        visitRepositoryMock
            .Setup(r => r.GetOrCreateAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(visit);

        var handler = new GetVisitCountQueryHandler(visitRepositoryMock.Object);

        // Act
        var result = await handler.Handle(new GetVisitCountQuery(), CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().Be(42);

        visitRepositoryMock.Verify(
            r => r.SaveAsync(It.IsAny<Visit>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}