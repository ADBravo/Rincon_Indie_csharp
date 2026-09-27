using RinconIndie.Domain.Users;

namespace RinconIndie.Domain.Comments;

public sealed class Comment
{
    public string Id { get; private set; } = null!;
    public string Text { get; private set; } = null!;
    public string? ImageUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string UserId { get; private set; } = null!;
    public User? User { get; private set; }

    private Comment()
    {
    }

    public static Comment Create(string text, string? imageUrl, string userId) => new()
    {
        Text = text,
        ImageUrl = imageUrl,
        UserId = userId,
        CreatedAt = DateTime.UtcNow,
    };

    /// <summary>
    /// Método de fábrica exclusivo para Infrastructure: reconstruye un
    /// Comment ya existente desde Firestore.
    /// </summary>
    public static Comment Restore(
        string id,
        string text,
        string? imageUrl,
        DateTime createdAt,
        string userId,
        User? user = null) => new()
        {
            Id = id,
            Text = text,
            ImageUrl = imageUrl,
            CreatedAt = createdAt,
            UserId = userId,
            User = user,
        };
    
    /// <summary>
    /// Infrastructure lo usa para asignar el Id que Firestore genera
    /// al crear el documento.
    /// </summary>
    public void AssignId(string id) => Id = id;
}