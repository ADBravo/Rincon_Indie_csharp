using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Comments;
using RinconIndie.Domain.Users;
using Google.Cloud.Firestore;

namespace RinconIndie.Infrastructure.Persistence.Repositories;

public sealed class CommentRepository(FirestoreDb firestoreDb) : ICommentRepository
{
    private const string CollectionName = "comments";
    private const string UsersCollectionName = "users";

    private CollectionReference Collection => firestoreDb.Collection(CollectionName);

    public async Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken)
    {
        var documentRef = Collection.Document();

        await documentRef.SetAsync(ToDictionary(comment), cancellationToken: cancellationToken);

        comment.AssignId(documentRef.Id);
        return comment;
    }

    public async Task<Comment?> GetByIdWithUserAsync(string id, CancellationToken cancellationToken)
    {
        var snapshot = await Collection.Document(id).GetSnapshotAsync(cancellationToken);
        if (!snapshot.Exists)
        {
            return null;
        }

        var user = await GetUserAsync(snapshot.GetValue<string>("userId"), cancellationToken);
        return MapToComment(snapshot, user);
    }

    public async Task<List<Comment>> GetAllWithUserAsync(CancellationToken cancellationToken)
    {
        var snapshot = await Collection.OrderByDescending("createdAt").GetSnapshotAsync(cancellationToken);

        var comments = new List<Comment>();

        foreach (var document in snapshot.Documents)
        {
            var user = await GetUserAsync(document.GetValue<string>("userId"), cancellationToken);
            comments.Add(MapToComment(document, user));
        }

        return comments;
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken)
    {
        var result = await Collection.Count().GetSnapshotAsync(cancellationToken);
        return (int)(result.Count ?? 0);
    }

    private async Task<User?> GetUserAsync(string userId, CancellationToken cancellationToken)
    {
        var snapshot = await firestoreDb.Collection(UsersCollectionName)
            .Document(userId)
            .GetSnapshotAsync(cancellationToken);

        if (!snapshot.Exists)
        {
            return null;
        }

        return User.Restore(
            snapshot.Id,
            snapshot.GetValue<string>("username"),
            snapshot.GetValue<string>("email"),
            snapshot.GetValue<string>("firstName"),
            snapshot.GetValue<string>("lastName"),
            snapshot.GetValue<DateTime>("birthDate"),
            snapshot.GetValue<string>("favoriteGenre"),
            snapshot.GetValue<string>("passwordHash"));
    }

    private static Comment MapToComment(DocumentSnapshot snapshot, User? user)
    {
        string? imageUrl = snapshot.ContainsField("imageUrl") ? snapshot.GetValue<string>("imageUrl") : null;

        return Comment.Restore(
            snapshot.Id,
            snapshot.GetValue<string>("text"),
            imageUrl,
            snapshot.GetValue<DateTime>("createdAt"),
            snapshot.GetValue<string>("userId"),
            user);
    }

    private static Dictionary<string, object?> ToDictionary(Comment comment) => new()
    {
        ["text"] = comment.Text,
        ["imageUrl"] = comment.ImageUrl,
        ["createdAt"] = comment.CreatedAt,
        ["userId"] = comment.UserId,
    };
}