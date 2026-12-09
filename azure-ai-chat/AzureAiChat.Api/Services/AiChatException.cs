namespace AzureAiChat.Api.Services;

public sealed class AiChatException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
