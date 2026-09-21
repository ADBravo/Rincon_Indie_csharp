namespace RinconIndie.Web.Models;

/// <summary>POST /api/ia/answer</summary>
public record IaQuestionRequest(string Query);

/// <summary>Respuesta de /api/ia/answer: { "success": true, "result": "..." }</summary>
public record IaAnswerResponse(bool Success, string? Result);

public enum ChatMessageType
{
    User,
    Ai,
    Loading,
    Error
}

/// <summary>Un mensaje del chat con la IA.</summary>
public record ChatMessage(int Id, ChatMessageType Type, string Text, DateTime Timestamp);
