namespace RinconIndie.Infrastructure.Persistence;

public sealed class FirestoreSettings
{
    public const string SectionName = "Firebase";

    public string ProjectId { get; init; } = null!;
    public string CredentialsFileName { get; init; } = null!;
}