using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using Xunit;

namespace RinconIndie.Api.IntegrationTests.Endpoints;

public class EmailEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public EmailEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Send_WithValidData_ShouldReturn200()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/email/send", new
        {
            name = "Juan Pérez",
            email = "juan@example.com",
            subject = "Consulta",
            message = "Mensaje de prueba",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Send_WithMissingFields_ShouldReturn400()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/email/send", new
        {
            name = "Juan Pérez",
            email = "juan@example.com",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Notify_WithValidEmail_ShouldReturn200()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/email/notify", new
        {
            email = "usuario@example.com",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Notify_WithInvalidEmail_ShouldReturn400()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/email/notify", new
        {
            email = "correo-sin-formato",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}