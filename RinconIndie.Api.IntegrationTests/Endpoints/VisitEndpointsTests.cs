using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using Xunit;

namespace RinconIndie.Api.IntegrationTests.Endpoints;

public class VisitEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public VisitEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record VisitResponse(int Visits);

    [Fact]
    public async Task GetIncrement_ShouldIncreaseCountByOneEachCall()
    {
        // Arrange
        var before = await _client.GetFromJsonAsync<VisitResponse>("/api/visit/count");

        // Act
        var response = await _client.GetAsync("/api/visit/increment");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var after = await response.Content.ReadFromJsonAsync<VisitResponse>();
        after!.Visits.Should().Be(before!.Visits + 1);
    }

    [Fact]
    public async Task GetCount_ShouldReturnCurrentCountWithoutIncrementing()
    {
        // Arrange
        await _client.GetAsync("/api/visit/increment");
        var afterIncrement = await _client.GetFromJsonAsync<VisitResponse>("/api/visit/count");

        // Act
        var secondCall = await _client.GetFromJsonAsync<VisitResponse>("/api/visit/count");

        // Assert
        secondCall!.Visits.Should().Be(afterIncrement!.Visits);
    }
}