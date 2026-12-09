using AzureAiChat.Api.Models;

namespace AzureAiChat.Api.Services;

public interface IAzureOpenAiChatService
{
    Task<string> GetReplyAsync(
        IReadOnlyList<AiChatMessage> messages,
        CancellationToken cancellationToken);
}
