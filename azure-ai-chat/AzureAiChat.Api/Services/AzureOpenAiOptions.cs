namespace AzureAiChat.Api.Services;

public sealed class AzureOpenAiOptions
{
    public const string SectionName = "AzureOpenAI";

    public string? Endpoint { get; set; }
    public string? Deployment { get; set; }
    public string? ApiKey { get; set; }
    public string ApiVersion { get; set; } = "2024-10-21";
}
