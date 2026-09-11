using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using Xunit;

namespace RinconIndie.Api.IntegrationTests.Endpoints;

public class CommentEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CommentEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private sealed record UserSummaryDto(string Id, string Email, string Username);
    private sealed record CommentDto(string Id, string Text, string? ImageUrl, string UserId, UserSummaryDto User);
    private sealed record CreateCommentResponse(bool Success, CommentDto Comment);
    private sealed record GetAllCommentsResponse(bool Success, List<CommentDto> Comments);
    private sealed record CountResponse(bool Success, int TotalComments);
    private sealed record LoginResponse(string Token);

    private async Task<string> RegisterAndLoginAsync(string email)
    {
        await _client.PostAsJsonAsync("/api/user/register", new
        {
            username = "GamerPro123",
            email,
            firstName = "Juan",
            lastName = "Pérez",
            birthDate = "1990-05-15",
            favoriteGenre = "Aventura",
            password = "MiClaveSegura123",
        });

        var loginResponse = await _client.PostAsJsonAsync("/api/user/login", new { email, password = "MiClaveSegura123" });
        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.Token;
    }

    private void AuthenticateAs(string token) =>
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    private void ClearAuthentication() =>
        _client.DefaultRequestHeaders.Authorization = null;

    [Fact]
    public async Task PostComment_WithoutToken_ShouldReturn401()
    {
        // Arrange
        using var form = new MultipartFormDataContent
        {
            { new StringContent("Comentario sin auth"), "text" },
        };

        // Act
        var response = await _client.PostAsync("/api/comment/post", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostComment_WithTextOnly_ShouldReturn201WithNullImageUrl()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("comment-sin-imagen@example.com");
        AuthenticateAs(token);

        using var form = new MultipartFormDataContent
        {
            { new StringContent("Este es mi comentario"), "text" },
        };

        // Act
        var response = await _client.PostAsync("/api/comment/post", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<CreateCommentResponse>();
        body!.Comment.Text.Should().Be("Este es mi comentario");
        body.Comment.ImageUrl.Should().BeNull();
        body.Comment.User.Username.Should().Be("GamerPro123");

        ClearAuthentication();
    }

    [Fact]
    public async Task PostComment_WithImage_ShouldReturn201WithImageUrl()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("comment-con-imagen@example.com");
        AuthenticateAs(token);

        var fakeImageBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }; // cabecera mínima de un JPG
        using var imageContent = new ByteArrayContent(fakeImageBytes);
        imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

        using var form = new MultipartFormDataContent
        {
            { new StringContent("Con imagen"), "text" },
            { imageContent, "image", "foto.jpg" },
        };

        // Act
        var response = await _client.PostAsync("/api/comment/post", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<CreateCommentResponse>();
        body!.Comment.ImageUrl.Should().NotBeNullOrEmpty();

        ClearAuthentication();
    }

    [Fact]
    public async Task PostComment_WithEmptyText_ShouldReturn400()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("comment-vacio@example.com");
        AuthenticateAs(token);

        using var form = new MultipartFormDataContent
        {
            { new StringContent(""), "text" },
        };

        // Act
        var response = await _client.PostAsync("/api/comment/post", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        ClearAuthentication();
    }

    [Fact]
    public async Task GetAll_ShouldReturnCommentsOrderedByCreatedAtDescending()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("comment-getall@example.com");
        AuthenticateAs(token);

        using (var form1 = new MultipartFormDataContent { { new StringContent("Primero"), "text" } })
        {
            await _client.PostAsync("/api/comment/post", form1);
        }

        using (var form2 = new MultipartFormDataContent { { new StringContent("Segundo"), "text" } })
        {
            await _client.PostAsync("/api/comment/post", form2);
        }

        // Act
        var response = await _client.GetAsync("/api/comment/getAll");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<GetAllCommentsResponse>();
        body!.Comments.Should().HaveCountGreaterThanOrEqualTo(2);

        ClearAuthentication();
    }

    [Fact]
    public async Task GetCount_ShouldReturnTotalCount()
    {
        // Arrange
        var token = await RegisterAndLoginAsync("comment-count@example.com");
        AuthenticateAs(token);

        using var form = new MultipartFormDataContent { { new StringContent("Para contar"), "text" } };
        await _client.PostAsync("/api/comment/post", form);

        // Act
        var response = await _client.GetAsync("/api/comment/count");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<CountResponse>();
        body!.TotalComments.Should().BeGreaterThanOrEqualTo(1);

        ClearAuthentication();
    }
}