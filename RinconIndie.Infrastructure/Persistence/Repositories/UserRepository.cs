using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Users;
using Google.Cloud.Firestore;

namespace RinconIndie.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(FirestoreDb firestoreDb) : IUserRepository
{
    private const string CollectionName = "users";

    private CollectionReference Collection => firestoreDb.Collection(CollectionName);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var snapshot = await Collection.WhereEqualTo("email", email).Limit(1).GetSnapshotAsync(cancellationToken);
        var document = snapshot.Documents.FirstOrDefault();

        return document is null ? null : MapToUser(document);
    }

    public async Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var snapshot = await Collection.Document(id).GetSnapshotAsync(cancellationToken);
        return snapshot.Exists ? MapToUser(snapshot) : null;
    }

    public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
    {
        var documentRef = Collection.Document();

        await documentRef.SetAsync(ToDictionary(user), cancellationToken: cancellationToken);

        user.AssignId(documentRef.Id);
        return user;
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken) =>
        Collection.Document(user.Id).SetAsync(ToDictionary(user), cancellationToken: cancellationToken);

    public async Task<int> CountAsync(CancellationToken cancellationToken)
    {
        var result = await Collection.Count().GetSnapshotAsync(cancellationToken);
        return (int)(result.Count ?? 0);
    }

    private static User MapToUser(DocumentSnapshot snapshot) => User.Restore(
        snapshot.Id,
        snapshot.GetValue<string>("username"),
        snapshot.GetValue<string>("email"),
        snapshot.GetValue<string>("firstName"),
        snapshot.GetValue<string>("lastName"),
        snapshot.GetValue<DateTime>("birthDate"),
        snapshot.GetValue<string>("favoriteGenre"),
        snapshot.GetValue<string>("passwordHash"));

    private static Dictionary<string, object> ToDictionary(User user) => new()
    {
        ["username"] = user.Username,
        ["email"] = user.Email,
        ["firstName"] = user.FirstName,
        ["lastName"] = user.LastName,
        ["birthDate"] = DateTime.SpecifyKind(user.BirthDate, DateTimeKind.Utc),
        ["favoriteGenre"] = user.FavoriteGenre,
        ["passwordHash"] = user.PasswordHash,
    };
}