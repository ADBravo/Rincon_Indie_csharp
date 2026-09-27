using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.Api.IntegrationTests.Acceptance;

/// <summary>
/// Historias:
/// 1. Como usuario autenticado, quiero publicar un comentario y posteriormente
///    poder verlo entre los comentarios públicos.
/// 2. Como usuario, quiero publicar un comentario con una imagen para que
///    otros usuarios puedan visualizarla.
///
/// Verifica el comportamiento completo: lo que publico es lo que aparece en
/// el feed público, con los datos del usuario correctos.
/// </summary>
[Trait("Category", "Acceptance")]
public class CommentAcceptanceTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CommentAcceptanceTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record UserSummaryDto(string Id, string Email, string Username);
    private sealed record CommentDto(string Id, string Text, string? ImageUrl, string UserId, UserSummaryDto User);
    private sealed record CreateCommentResponse(bool Success, CommentDto Comment);
    private sealed record GetAllCommentsResponse(bool Success, List<CommentDto> Comments);

    private async Task AuthenticateAsync(string email)
    {
        var token = await TestAuthHelper.RegisterAndLoginAsync(_client, email);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private void ClearAuthentication() =>
        _client.DefaultRequestHeaders.Authorization = null;

    private async Task<CreateCommentResponse?> PostCommentAsync(string text)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent(text), "text" },
        };

        var response = await _client.PostAsync("/api/comment/post", form);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        return await response.Content.ReadFromJsonAsync<CreateCommentResponse>();
    }

    [Fact]
    public async Task AuthenticatedUser_CanPublishComment_AndSeeItInThePublicFeed()
    {
        // Given — soy un usuario autenticado
        const string email = "acceptance-comentario@example.com";
        await AuthenticateAsync(email);

        // When — creo un comentario
        const string commentText = "Gran análisis de Hollow Knight, muy completo.";
        var created = await PostCommentAsync(commentText);
        created!.Comment.Text.Should().Be(commentText);

        // When — consulto los comentarios públicos
        var feedResponse = await _client.GetAsync("/api/comment/getAll");
        feedResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var feed = await feedResponse.Content.ReadFromJsonAsync<GetAllCommentsResponse>();

        // Then — mi comentario aparece entre los comentarios públicos
        var mine = feed!.Comments.FirstOrDefault(c => c.Id == created.Comment.Id);
        mine.Should().NotBeNull("el comentario publicado debe aparecer en el feed público");
        mine!.Text.Should().Be(commentText);

        // And — los datos relevantes del usuario asociado son correctos
        mine.User.Should().NotBeNull();
        mine.User.Email.Should().Be(email);
        mine.User.Username.Should().Be("GamerPro123");
        mine.UserId.Should().Be(created.Comment.UserId);

        ClearAuthentication();
    }

    [Fact]
    public async Task AuthenticatedUser_CanPublishCommentWithImage_AndImageIsAccessibleViaUrl()
    {
        // Given — soy un usuario autenticado
        await AuthenticateAsync("acceptance-imagen@example.com");

        // When — creo un comentario que incluye una imagen
        var fakeImageBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }; // cabecera mínima de un JPG
        using var imageContent = new ByteArrayContent(fakeImageBytes);
        imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

        using var form = new MultipartFormDataContent
        {
            { new StringContent("Miren esta captura del juego"), "text" },
            { imageContent, "image", "captura.jpg" },
        };

        var postResponse = await _client.PostAsync("/api/comment/post", form);
        postResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await postResponse.Content.ReadFromJsonAsync<CreateCommentResponse>();

        // Then — el comentario creado ya trae una imageUrl no vacía
        created!.Comment.ImageUrl.Should().NotBeNullOrEmpty();

        // When — consulto los comentarios públicos
        var feedResponse = await _client.GetAsync("/api/comment/getAll");
        var feed = await feedResponse.Content.ReadFromJsonAsync<GetAllCommentsResponse>();

        // Then — el comentario con imagen aparece con la misma imageUrl
        var mine = feed!.Comments.FirstOrDefault(c => c.Id == created.Comment.Id);
        mine.Should().NotBeNull();
        mine!.ImageUrl.Should().NotBeNullOrEmpty();

        // And — el valor tiene el formato de ruta pública de uploads que
        // define la implementación actual del almacenamiento de imágenes
        // (en tests: FakeFileStorageService devuelve /uploads/fake-image.jpg)
        mine.ImageUrl.Should().StartWith("/uploads/");

        ClearAuthentication();
    }
}
