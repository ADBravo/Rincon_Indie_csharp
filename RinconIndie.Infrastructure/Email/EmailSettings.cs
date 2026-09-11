namespace RinconIndie.Infrastructure.Email;

public sealed class EmailSettings
{
    public const string SectionName = "Email";

    public string User { get; init; } = null!;
    public string Password { get; init; } = null!;
}