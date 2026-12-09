using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AzureAiChat.Api.Models;
using Microsoft.Extensions.Options;

namespace AzureAiChat.Api.Services;

public sealed class AzureOpenAiChatService(
    HttpClient httpClient,
    IOptions<AzureOpenAiOptions> options,
    ILogger<AzureOpenAiChatService> logger) : IAzureOpenAiChatService
{
    private const string SystemMessage =
        "You are a helpful assistant for a customer-management learning app. " +
        "You cannot access or change customer records. Never ask for passwords, API keys, or sensitive personal information.";

    public async Task<string> GetReplyAsync(
        IReadOnlyList<AiChatMessage> messages,
        CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.Endpoint)
            || !Uri.TryCreate(settings.Endpoint, UriKind.Absolute, out var endpoint)
            || endpoint.Scheme != Uri.UriSchemeHttps
            || !string.IsNullOrWhiteSpace(endpoint.UserInfo)
            || string.IsNullOrWhiteSpace(settings.Deployment)
            || string.IsNullOrWhiteSpace(settings.ApiKey)
            || string.IsNullOrWhiteSpace(settings.ApiVersion))
        {
            logger.LogWarning("Azure OpenAI chat was requested without valid server configuration.");
            throw new AiChatException(
                StatusCodes.Status503ServiceUnavailable,
                "Azure OpenAI is not configured. Follow the setup instructions in the README.");
        }

        var endpointRoot = new Uri(endpoint.GetLeftPart(UriPartial.Authority) + "/");
        var requestUri = new Uri(
            endpointRoot,
            $"openai/deployments/{Uri.EscapeDataString(settings.Deployment)}/chat/completions" +
            $"?api-version={Uri.EscapeDataString(settings.ApiVersion)}");
        var requestMessages = new List<AzureChatMessage>(messages.Count + 1)
        {
            new("system", SystemMessage)
        };
        requestMessages.AddRange(messages.Select(message =>
            new AzureChatMessage(message.Role!, message.Content!)));

        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
        request.Headers.Add("api-key", settings.ApiKey);
        request.Content = JsonContent.Create(new AzureChatRequest(
            requestMessages,
            MaxTokens: 500,
            Temperature: 0.7));

        HttpResponseMessage response;
        try
        {
            response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "Azure OpenAI chat request timed out.");
            throw new AiChatException(
                StatusCodes.Status504GatewayTimeout,
                "The AI provider took too long to respond.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Azure OpenAI could not be reached.");
            throw new AiChatException(
                StatusCodes.Status502BadGateway,
                "The AI provider could not be reached.");
        }

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                logger.LogWarning("Azure OpenAI rate-limited a chat request.");
                throw new AiChatException(
                    StatusCodes.Status503ServiceUnavailable,
                    "The AI service is busy. Please try again shortly.");
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Azure OpenAI returned HTTP {StatusCode}.",
                    (int)response.StatusCode);
                throw new AiChatException(
                    StatusCodes.Status502BadGateway,
                    "The AI provider could not complete the request.");
            }

            AzureChatCompletion? completion;
            try
            {
                await using var responseStream =
                    await response.Content.ReadAsStreamAsync(cancellationToken);
                completion = await JsonSerializer.DeserializeAsync<AzureChatCompletion>(
                    responseStream,
                    cancellationToken: cancellationToken);
            }
            catch (JsonException exception)
            {
                logger.LogWarning(exception, "Azure OpenAI returned an invalid chat response.");
                throw new AiChatException(
                    StatusCodes.Status502BadGateway,
                    "The AI provider returned an invalid response.");
            }
            catch (HttpRequestException exception)
            {
                logger.LogWarning(exception, "Azure OpenAI response could not be read.");
                throw new AiChatException(
                    StatusCodes.Status502BadGateway,
                    "The AI provider response could not be read.");
            }
            catch (IOException exception)
            {
                logger.LogWarning(exception, "Azure OpenAI response stream was interrupted.");
                throw new AiChatException(
                    StatusCodes.Status502BadGateway,
                    "The AI provider response could not be read.");
            }

            var reply = completion?.Choices?.FirstOrDefault()?.Message?.Content;
            if (string.IsNullOrWhiteSpace(reply))
            {
                logger.LogWarning("Azure OpenAI returned no assistant message.");
                throw new AiChatException(
                    StatusCodes.Status502BadGateway,
                    "The AI provider returned an empty response.");
            }

            return reply;
        }
    }

    private sealed record AzureChatRequest(
        [property: JsonPropertyName("messages")] IReadOnlyList<AzureChatMessage> Messages,
        [property: JsonPropertyName("max_tokens")] int MaxTokens,
        [property: JsonPropertyName("temperature")] double Temperature);

    private sealed record AzureChatMessage(
        [property: JsonPropertyName("role")] string Role,
        [property: JsonPropertyName("content")] string Content);

    private sealed record AzureChatCompletion(
        [property: JsonPropertyName("choices")] IReadOnlyList<AzureChatChoice>? Choices);

    private sealed record AzureChatChoice(
        [property: JsonPropertyName("message")] AzureChatMessageContent? Message);

    private sealed record AzureChatMessageContent(
        [property: JsonPropertyName("content")] string? Content);
}
