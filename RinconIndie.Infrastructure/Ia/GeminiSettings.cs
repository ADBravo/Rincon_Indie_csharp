namespace RinconIndie.Infrastructure.Ia;

public sealed class GeminiSettings
{
    public const string SectionName = "Gemini";

    public string ApiKey { get; init; } = null!;

    /// <summary>
    /// Sin valor por defecto a propósito: el modelo SIEMPRE viene de la
    /// configuración (Gemini:Model en appsettings*.json). Así cambiar el
    /// modelo es solo tocar el appsettings, sin recompilar nada.
    /// </summary>
    public required string Model { get; init; }
}