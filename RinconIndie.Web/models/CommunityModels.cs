namespace RinconIndie.Web.Models;

/// <summary>Autor de un comentario (el bloque "user" que devuelve la API).</summary>
public record CommentUser(string Id, string Email, string Username);

/// <summary>Un comentario. ImageUrl es relativa a la API, por ejemplo "/uploads/123-foto.jpg".</summary>
public record CommentItem(
    string Id,
    string Text,
    string? ImageUrl,
    DateTime CreatedAt,
    string UserId,
    CommentUser? User);

/// <summary>GET /api/comment/getAll</summary>
public record CommentsResponse(bool Success, List<CommentItem>? Comments);

/// <summary>POST /api/comment/post</summary>
public record CommentResponse(bool Success, CommentItem? Comment);

/// <summary>GET /api/comment/count</summary>
public record CommentCountResponse(bool Success, int TotalComments);

/// <summary>GET /api/user/count</summary>
public record UserCountResponse(bool Success, int TotalUsers);
