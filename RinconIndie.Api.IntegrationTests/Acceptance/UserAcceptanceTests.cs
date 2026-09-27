using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.Api.IntegrationTests.Acceptance;

/// <summary>
/// Historia: Registro y perfil.
/// Como visitante, quiero registrarme e iniciar sesión para poder consultar mi perfil.
///
/// Verifica el flujo completo (registro → login → token → perfil) comparando
/// los DATOS, no solo los códigos de estado HTTP.
/// </summary>
[Trait("Category", "Acceptance")]
public class UserAcceptanceTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UserAcceptanceTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record UserDto(string Id, string Username, string Email);
    private sealed record LoginResponse(string Token, UserDto User);
    private sealed record ProfileDto(
        string Id, string Username, string Email,
        string FirstName, string LastName, string FavoriteGenre);
    private sealed record ProfileResponse(ProfileDto Profile);

    [Fact]
    public async Task Visitor_CanRegister_Login_AndSeeOwnProfileData()
    {
        const string email = "acceptance-perfil@example.com";

        // Given — soy un visitante nuevo
        // When — me registro con datos válidos
        var registerResponse = await _client.PostAsJsonAsync("/api/user/register", new
        {
            username = "AcceptanceUser",
            email,
            firstName = "Adrián",
            lastName = "García",
            birthDate = "1995-03-20",
            favoriteGenre = "Metroidvania",
            password = TestAuthHelper.TestPassword,
        });

        // Then — el registro acepta mis datos
        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // When — inicio sesión
        var loginResponse = await _client.PostAsJsonAsync("/api/user/login", new
        {
            email,
            password = TestAuthHelper.TestPassword,
        });

        // Then — obtengo un token y el login confirma mi identidad
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        login!.Token.Should().NotBeNullOrEmpty();
        login.User.Email.Should().Be(email);
        login.User.Username.Should().Be("AcceptanceUser");

        // When — consulto mi perfil con el token
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
        var profileResponse = await _client.GetAsync("/api/user/profile");

        // Then — obtengo los mismos datos con los que me registré
        profileResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var profile = await profileResponse.Content.ReadFromJsonAsync<ProfileResponse>();
        profile!.Profile.Id.Should().Be(login.User.Id);
        profile.Profile.Username.Should().Be("AcceptanceUser");
        profile.Profile.Email.Should().Be(email);
        profile.Profile.FirstName.Should().Be("Adrián");
        profile.Profile.LastName.Should().Be("García");
        profile.Profile.FavoriteGenre.Should().Be("Metroidvania");

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
