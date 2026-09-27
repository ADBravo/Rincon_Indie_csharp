using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Reqnroll;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.BddTests.Bindings;

/// <summary>
/// Historia 1 — Registro → Login → Perfil.
/// Steps BDD que reutilizan la misma infraestructura de los Acceptance Tests
/// (CustomWebApplicationFactory con fakes + flujo real de autenticación JWT).
/// </summary>
[Binding]
public sealed class GestionUsuariosSteps(CustomWebApplicationFactory factory)
{
    private const string Email = "bdd-perfil@example.com";
    private const string Username = "AcceptanceUser";
    private const string FirstName = "Adrián";
    private const string LastName = "García";
    private const string FavoriteGenre = "Metroidvania";

    private readonly HttpClient _client = factory.CreateClient();

    private HttpResponseMessage? _registerResponse;
    private HttpResponseMessage? _loginResponse;
    private HttpResponseMessage? _profileResponse;
    private LoginPayload? _login;
    private ProfileResponsePayload? _profile;

    private sealed record UserDto(string Id, string Username, string Email);
    private sealed record LoginPayload(string Token, UserDto User);
    private sealed record ProfileDto(
        string Id, string Username, string Email,
        string FirstName, string LastName, string FavoriteGenre);
    private sealed record ProfileResponsePayload(ProfileDto Profile);

    [Given("soy un visitante nuevo")]
    public void DadoSoyUnVisitanteNuevo()
    {
        // Sin sesión previa: no hay nada que arreglar, el cliente empieza limpio.
    }

    [When("me registro con datos válidos")]
    public async Task CuandoMeRegistroConDatosValidos()
    {
        _registerResponse = await _client.PostAsJsonAsync("/api/user/register", new
        {
            username = Username,
            email = Email,
            firstName = FirstName,
            lastName = LastName,
            birthDate = "1995-03-20",
            favoriteGenre = FavoriteGenre,
            password = TestAuthHelper.TestPassword,
        });
    }

    [When("inicio sesión")]
    public async Task CuandoInicioSesion()
    {
        _loginResponse = await _client.PostAsJsonAsync("/api/user/login", new
        {
            email = Email,
            password = TestAuthHelper.TestPassword,
        });

        _login = await _loginResponse.Content.ReadFromJsonAsync<LoginPayload>();
    }

    [When("consulto mi perfil")]
    public async Task CuandoConsultoMiPerfil()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _login!.Token);
        _profileResponse = await _client.GetAsync("/api/user/profile");
        _profile = await _profileResponse.Content.ReadFromJsonAsync<ProfileResponsePayload>();
    }

    [Then("debo obtener los mismos datos con los que me registré")]
    public void EntoncesObtengoLosMismosDatos()
    {
        // El registro acepta mis datos y el login confirma mi identidad.
        _registerResponse!.StatusCode.Should().Be(HttpStatusCode.Created);
        _loginResponse!.StatusCode.Should().Be(HttpStatusCode.OK);
        _login!.Token.Should().NotBeNullOrEmpty();
        _login.User.Email.Should().Be(Email);
        _login.User.Username.Should().Be(Username);

        // El perfil obtenido con el token coincide con lo que me registré.
        _profileResponse!.StatusCode.Should().Be(HttpStatusCode.OK);
        var profile = _profile!.Profile;
        profile.Id.Should().Be(_login.User.Id);
        profile.Username.Should().Be(Username);
        profile.Email.Should().Be(Email);
        profile.FirstName.Should().Be(FirstName);
        profile.LastName.Should().Be(LastName);
        profile.FavoriteGenre.Should().Be(FavoriteGenre);
    }
}
