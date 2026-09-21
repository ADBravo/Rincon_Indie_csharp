using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RinconIndie.Web.Models;

namespace RinconIndie.Web.Services;

public record CommentsResult(bool Success, List<CommentItem> Comments, string? Message = null);
public record CommentResult(bool Success, CommentItem? Comment = null, string? Message = null);

/// <summary>Comentarios de la comunidad: listar, contar y publicar (con imagen opcional).</summary>
public class CommunityService(HttpClient http)
{
    /// <summary>Tamaño máximo de imagen que acepta la API: 10 MB.</summary>
    public const long MaxImageBytes = 10 * 1024 * 1024;

    /// <summary>Comprueba una imagen antes de enviarla. Devuelve el mensaje de error, o null si es válida.</summary>
    public static string? ValidateImage(string contentType, long size)
    {
        var type = contentType?.ToLowerInvariant();
        if (type is not ("image/jpeg" or "image/jpg" or "image/png"))
        {
            return "La imagen debe ser JPG, JPEG o PNG.";
        }

        if (size > MaxImageBytes)
        {
            return "La imagen no puede superar los 10 MB.";
        }

        return null;
    }

    public async Task<CommentsResult> GetCommentsAsync()
    {
        try
        {
            var response = await http.GetAsync("api/comment/getAll");
            if (!response.IsSuccessStatusCode)
            {
                return new CommentsResult(false, [], await ApiErrors.ReadAsync(response, "Error al obtener comentarios"));
            }

            var data = await response.Content.ReadFromJsonAsync<CommentsResponse>();
            return new CommentsResult(true, data?.Comments ?? []);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        {
            return new CommentsResult(false, [], "No se pudo conectar con el servidor.");
        }
    }

    public async Task<int> GetCommentCountAsync()
    {
        try
        {
            var data = await http.GetFromJsonAsync<CommentCountResponse>("api/comment/count");
            return data?.TotalComments ?? 0;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        {
            return 0;
        }
    }

    public async Task<int> GetUserCountAsync()
    {
        try
        {
            var data = await http.GetFromJsonAsync<UserCountResponse>("api/user/count");
            return data?.TotalUsers ?? 0;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        {
            return 0;
        }
    }

    /// <summary>Publica un comentario. La API espera multipart/form-data con "text" y, opcionalmente, "image".</summary>
    public async Task<CommentResult> PostCommentAsync(string text, Stream? image, string? fileName, string? contentType)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(text), "text");

            if (image is not null)
            {
                var imageContent = new StreamContent(image);
                imageContent.Headers.ContentType = new MediaTypeHeaderValue(contentType ?? "application/octet-stream");
                content.Add(imageContent, "image", fileName ?? "imagen");
            }

            var response = await http.PostAsync("api/comment/post", content);
            if (!response.IsSuccessStatusCode)
            {
                return new CommentResult(false, Message: await ApiErrors.ReadAsync(response, "Error al publicar comentario"));
            }

            var data = await response.Content.ReadFromJsonAsync<CommentResponse>();
            return data?.Comment is null
                ? new CommentResult(false, Message: "Respuesta inesperada del servidor.")
                : new CommentResult(true, data.Comment);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        {
            return new CommentResult(false, Message: "No se pudo conectar con el servidor.");
        }
    }
}
