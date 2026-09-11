namespace RinconIndie.Infrastructure.Ia;

public sealed class GeminiSettings
{
    public const string SectionName = "Gemini";

    public string ApiKey { get; init; } = null!;
    public string Model { get; init; } = "gemini-2.5-flash-lite";
}