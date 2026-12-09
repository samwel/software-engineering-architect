using AzureAiChat.Api.Models;
using AzureAiChat.Api.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace AzureAiChat.Api.Endpoints;

public static class AiChatEndpoints
{
    private const int MaximumMessages = 12;
    private const int MaximumMessageLength = 2000;
    private const int MaximumConversationCharacters = 12000;

    public static RouteGroupBuilder MapAiChatEndpoints(this RouteGroupBuilder routes)
    {
        routes.MapPost("/chat", async (
            AiChatRequest? request,
            IAzureOpenAiChatService chatService,
            CancellationToken cancellationToken) =>
        {
            var validationErrors = ValidateRequest(request);
            if (validationErrors.Count != 0)
            {
                return Results.ValidationProblem(validationErrors);
            }

            try
            {
                var reply = await chatService.GetReplyAsync(
                    request!.Messages!,
                    cancellationToken);
                return Results.Ok(new AiChatResponse(reply));
            }
            catch (AiChatException exception)
            {
                return Results.Problem(
                    statusCode: exception.StatusCode,
                    title: "AI chat unavailable",
                    detail: exception.Message);
            }
        })
        .RequireRateLimiting("chat")
        .WithName("ChatWithAzureOpenAI")
        .WithSummary("Send a message to the Azure OpenAI assistant")
        .WithDescription("Accepts a short conversation and returns an assistant reply. Requires an authenticated customer, staff member, or admin.")
        .Produces<AiChatResponse>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status429TooManyRequests)
        .ProducesProblem(StatusCodes.Status502BadGateway)
        .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
        .ProducesProblem(StatusCodes.Status504GatewayTimeout);

        return routes;
    }

    private static Dictionary<string, string[]> ValidateRequest(AiChatRequest? request)
    {
        var errors = new Dictionary<string, string[]>();
        var messages = request?.Messages;

        if (messages is null || messages.Count is < 1 or > MaximumMessages)
        {
            errors["messages"] = [$"Provide between 1 and {MaximumMessages} messages."];
            return errors;
        }

        var totalCharacters = 0;
        for (var index = 0; index < messages.Count; index++)
        {
            var message = messages[index];
            if (message is null)
            {
                errors[$"messages[{index}]"] = ["Message is required."];
                continue;
            }

            if (message.Role is not ("user" or "assistant"))
            {
                errors[$"messages[{index}].role"] = ["Role must be user or assistant."];
            }

            if (string.IsNullOrWhiteSpace(message.Content)
                || message.Content.Length > MaximumMessageLength)
            {
                errors[$"messages[{index}].content"] =
                    [$"Message content is required and must be {MaximumMessageLength} characters or fewer."];
                continue;
            }

            totalCharacters += message.Content.Length;
        }

        if (messages[^1]?.Role != "user")
        {
            errors["messages"] = ["The conversation must end with a user message."];
        }

        if (totalCharacters > MaximumConversationCharacters)
        {
            errors["messages"] =
                [$"The conversation must be {MaximumConversationCharacters} characters or fewer."];
        }

        return errors;
    }
}
