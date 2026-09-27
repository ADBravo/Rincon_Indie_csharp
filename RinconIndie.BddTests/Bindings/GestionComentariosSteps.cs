using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Reqnroll;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.BddTests.Bindings;

/// <summary>
/// Historias 2 y 3 — Comentarios en la comunidad (con y sin imagen).
/// Los datos publicados deben ser exactamente los que aparecen en el feed
/// público, con la URL de imagen en el formato público de /uploads.
/// </summary>
[Binding]
public sealed class GestionComentariosSteps(CustomWebApplicationFactory factory)
{
    private const string Email = "bdd-comentario@example.com";

    private readonly HttpClient _client = factory.CreateClient();

    private string _comentarioTexto = string.Empty;
    private CreateCommentPayload? _creado;
    private GetAllCommentsPayload? _feed;

    private sealed record UserSummaryDto(string Id, string Email, string Username);
    private sealed record CommentDto(string Id, string Text, string? ImageUrl, string UserId, UserSummaryDto User);
    private sealed record CreateCommentPayload(bool Success, CommentDto Comment);
    private sealed record GetAllCommentsPayload(bool Success, List<CommentDto> Comments);

    [Given("que soy un usuario autenticado")]
    public async Task DadoSoyUnUsuarioAutenticado()
    {
        var token = await TestAuthHelper.RegisterAndLoginAsync(_client, Email);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    [When("creo un comentario {string}")]
    public async Task CuandoCreoUnComentario(string texto)
    {
        _comentarioTexto = texto;

        using var form = new MultipartFormDataContent
        {
            { new StringContent(texto), "text" },
        };

        var response = await _client.PostAsync("/api/comment/post", form);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        _creado = await response.Content.ReadFromJsonAsync<CreateCommentPayload>();
    }

    [When("creo un comentario con imagen {string}")]
    public async Task CuandoCreoUnComentarioConImagen(string texto)
    {
        _comentarioTexto = texto;

        var fakeImageBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }; // cabecera mínima de un JPG
        using var imageContent = new ByteArrayContent(fakeImageBytes);
        imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

        using var form = new MultipartFormDataContent
        {
            { new StringContent(texto), "text" },
            { imageContent, "image", "captura.jpg" },
        };

        var response = await _client.PostAsync("/api/comment/post", form);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        _creado = await response.Content.ReadFromJsonAsync<CreateCommentPayload>();
    }

    [When("consulto los comentarios públicos")]
    public async Task CuandoConsultoLosComentariosPublicos()
    {
        var response = await _client.GetAsync("/api/comment/getAll");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        _feed = await response.Content.ReadFromJsonAsync<GetAllCommentsPayload>();
    }

    [Then("mi comentario aparece en el feed")]
    public void EntoncesMiComentarioApareceEnElFeed()
    {
        _creado!.Comment.Text.Should().Be(_comentarioTexto);

        var mine = _feed!.Comments.FirstOrDefault(c => c.Id == _creado.Comment.Id);
        mine.Should().NotBeNull("el comentario publicado debe aparecer en el feed público");
        mine!.Text.Should().Be(_comentarioTexto);
    }

    [Then("los datos del usuario asociado son los míos")]
    public void EntoncesLosDatosDelUsuarioSonLosMios()
    {
        var mine = _feed!.Comments.First(c => c.Id == _creado!.Comment.Id);

        mine.User.Should().NotBeNull();
        mine.User.Email.Should().Be(Email);
        mine.User.Username.Should().Be("GamerPro123");
        mine.UserId.Should().Be(_creado!.Comment.UserId);
    }

    [Then("el comentario creado trae una imageUrl no vacía")]
    public void EntoncesElComentarioTieneImageUrlNoVacia()
    {
        _creado!.Comment.ImageUrl.Should().NotBeNullOrEmpty();
    }

    [Then("el comentario aparece en el feed con la misma imageUrl")]
    public void EntoncesApareceEnElFeedConLaMismaImageUrl()
    {
        var mine = _feed!.Comments.First(c => c.Id == _creado!.Comment.Id);
        mine.Should().NotBeNull();
        mine!.ImageUrl.Should().NotBeNullOrEmpty();
        mine.ImageUrl.Should().Be(_creado!.Comment.ImageUrl);
    }

    [Then("el valor tiene el formato de ruta pública de uploads")]
    public void EntoncesElValorTieneFormatoDeRutaPublicaDeUploads()
    {
        var mine = _feed!.Comments.First(c => c.Id == _creado!.Comment.Id);
        // En testing lo produce FakeFileStorageService: /uploads/fake-image.jpg
        mine.ImageUrl.Should().StartWith("/uploads/");
    }
}
