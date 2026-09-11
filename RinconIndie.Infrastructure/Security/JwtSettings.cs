namespace RinconIndie.Infrastructure.Security;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; init; } = null!;
    public int ExpiresInMinutes { get; init; }
}