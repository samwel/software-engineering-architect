namespace AzureAiChat.Api.Models;

/// <summary>Conversation messages submitted to the AI assistant.</summary>
public sealed record AiChatRequest
{
    public IReadOnlyList<AiChatMessage>? Messages { get; init; }
}

/// <summary>A single user or assistant message in the conversation.</summary>
public sealed record AiChatMessage
{
    public string? Role { get; init; }
    public string? Content { get; init; }
}

/// <summary>The assistant's reply.</summary>
public sealed record AiChatResponse(string Message);
