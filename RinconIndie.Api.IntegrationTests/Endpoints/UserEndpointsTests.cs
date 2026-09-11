using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using Xunit;

namespace RinconIndie.Api.IntegrationTests.Endpoints;

public class UserEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UserEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record UserDto(string Id, string Username, string Email);
    private sealed record RegisterResponse(UserDto User);
    private sealed record LoginResponse(string Token, UserDto User);
    private sealed record ProfileDto(string Id, string Username, string Email, string FirstName, string LastName, string FavoriteGenre);
    private sealed record ProfileResponse(ProfileDto Profile);
    private sealed record UpdateProfileResponse(ProfileDto User);
    private sealed record CountResponse(bool Success, int TotalUsers);

    private static object ValidRegisterBody(string email) => new
    {
        username = "GamerPro123",
        email,
        firstName = "Juan",
        lastName = "Pérez",
        birthDate = "1990-05-15",
        favoriteGenre = "Aventura",
        password = "MiClaveSegura123",
    };

    private async Task<string> RegisterAndLoginAsync(string email)
    {
        await _client.PostAsJsonAsync("/api/user/register", ValidRegisterBody(email));

        var loginResponse = await _client.PostAsJsonAsync("/api/user/login", new
        {
            email,
            password = "MiClaveSegura123",
        });

        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.Token;
    }

    [Fact]
    public async Task Register_WithValidData_ShouldReturn201()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/user/register", ValidRegisterBody("nuevo@example.com"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<RegisterResponse>();
        body!.User.Username.Should().Be("GamerPro123");
        body.User.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturn409()
    {
        // Arrange
        await _client.PostAsJsonAsync("/api/user/register", ValidRegisterBody("duplicado@example.com"));

        // Act
        var response = await _client.PostAsJsonAsync("/api/user/register", ValidRegisterBody("duplicado@example.com"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ShouldReturn400()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/user/register", ValidRegisterBody("correo-invalido"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithCorrectCredentials_ShouldReturn200WithToken()
    {
        // Arrange
        await _client.PostAsJsonAsync("/api/user/register", ValidRegisterBody("login-ok@example.com"));

        // Act
        var response = await _client.PostAsJsonAsync("/api/user/login", new
        {
            email = "login-ok@example.com",
            password = "MiClaveSegura123",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        body!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShouldReturn401()
    {
        // Arrange
        await _client.PostAsJsonAsync("/api/user/register", ValidRegisterBody("login-fail@example.com"));

        // Act
        var response = await _client.PostAsJsonAsync("/api/user/login", new
        {
            email = "login-fail@example.com",
            password = "ClaveIncorrecta",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_WithNonExistentEmail_ShouldReturn404()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/user/login", new
        {
            email = "no-existe@example.com",
            password = "cualquiera",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetProfile_WithoutToken_ShouldReturn401()
    {
        // Act
        var response = await _client.GetAsync("/api/user/profile");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetProfile_WithValidToken_ShouldReturn200()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("perfil@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/profile");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        body!.Profile.Email.Should().Be("perfil@example.com");

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task UpdateProfile_WithValidToken_ShouldUpdateOnlyProvidedFields()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("update@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/profile", new
        {
            username = "adrian_dev",
            favoriteGenre = "Thriller",
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<UpdateProfileResponse>();
        body!.User.Username.Should().Be("adrian_dev");
        body.User.FavoriteGenre.Should().Be("Thriller");
        body.User.FirstName.Should().Be("Juan"); // no se tocó

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task GetCount_WithoutToken_ShouldReturn401()
    {
        // Act
        var response = await _client.GetAsync("/api/user/count");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetCount_WithValidToken_ShouldReturn200()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("count@example.com");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/count");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        _client.DefaultRequestHeaders.Authorization = null;
    }
}