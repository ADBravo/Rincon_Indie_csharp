using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Visits.Commands.IncrementVisit;
using RinconIndie.Domain.Visits;
using Xunit;

namespace RinconIndie.Application.Tests.Visits.Commands;

public class IncrementVisitCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldIncrementAndPersistVisit()
    {
        // Arrange
        var visit = Visit.Restore(count: 41);

        var visitRepositoryMock = new Mock<IVisitRepository>();
        visitRepositoryMock
            .Setup(r => r.GetOrCreateAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(visit);

        var handler = new IncrementVisitCommandHandler(visitRepositoryMock.Object);

        // Act
        var result = await handler.Handle(new IncrementVisitCommand(), CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().Be(42);

        visitRepositoryMock.Verify(
            r => r.SaveAsync(It.Is<Visit>(v => v.Count == 42), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}