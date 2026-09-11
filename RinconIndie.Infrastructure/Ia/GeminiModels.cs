using System.Text.Json.Serialization;

namespace RinconIndie.Infrastructure.Ia;

public sealed record GeminiRequest(
    [property: JsonPropertyName("contents")] List<GeminiContent> Contents);

public sealed record GeminiContent(
    [property: JsonPropertyName("parts")] List<GeminiPart> Parts);

public sealed record GeminiPart(
    [property: JsonPropertyName("text")] string Text);

public sealed record GeminiResponse(
    [property: JsonPropertyName("candidates")] List<GeminiCandidate>? Candidates);

public sealed record GeminiCandidate(
    [property: JsonPropertyName("content")] GeminiContent? Content);