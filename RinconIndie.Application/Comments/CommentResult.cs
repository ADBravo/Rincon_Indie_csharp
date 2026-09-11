namespace RinconIndie.Application.Comments;

public sealed record CommentUserSummary(string Id, string Email, string Username);

public sealed record CommentResult(
    string Id,
    string Text,
    string? ImageUrl,
    DateTime CreatedAt,
    string UserId,
    CommentUserSummary User);