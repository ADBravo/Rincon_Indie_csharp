using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Visits;
using Google.Cloud.Firestore;

namespace RinconIndie.Infrastructure.Persistence.Repositories;

public sealed class VisitRepository(FirestoreDb firestoreDb) : IVisitRepository
{
    private const string CollectionName = "visits";
    private const string CounterDocumentId = "counter";

    private DocumentReference CounterDocument =>
        firestoreDb.Collection(CollectionName).Document(CounterDocumentId);

    public async Task<Visit> GetOrCreateAsync(CancellationToken cancellationToken)
    {
        var snapshot = await CounterDocument.GetSnapshotAsync(cancellationToken);

        if (snapshot.Exists)
        {
            return Visit.Restore(snapshot.GetValue<int>("count"));
        }

        var visit = Visit.CreateNew();

        await CounterDocument.SetAsync(
            new Dictionary<string, object> { ["count"] = visit.Count },
            cancellationToken: cancellationToken);

        return visit;
    }

    public Task SaveAsync(Visit visit, CancellationToken cancellationToken) =>
        CounterDocument.SetAsync(
            new Dictionary<string, object> { ["count"] = visit.Count },
            cancellationToken: cancellationToken);
}