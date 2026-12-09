# Azure AI Chat

A small, standalone chat app in its own folder. The browser talks to a local
ASP.NET Core API, which calls your Azure OpenAI deployment. The API key stays
on the server and is not sent to the browser.

## Requirements

- .NET SDK 11
- An Azure OpenAI resource and a deployed chat model

This project does not create Azure resources. Model usage may incur Azure
charges.

## Configure Azure OpenAI

From the repository root, initialize .NET User Secrets once:

```powershell
dotnet user-secrets init --project azure-ai-chat\AzureAiChat.Api
```

Set your resource endpoint, model deployment name, and API key:

```powershell
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://<resource>.openai.azure.com/" --project azure-ai-chat\AzureAiChat.Api
dotnet user-secrets set "AzureOpenAI:Deployment" "<your-deployment-name>" --project azure-ai-chat\AzureAiChat.Api
dotnet user-secrets set "AzureOpenAI:ApiKey" "<your-api-key>" --project azure-ai-chat\AzureAiChat.Api
```

Do not put the API key in `appsettings.json`, source control, or browser code.

## Run locally

From the repository root:

```powershell
dotnet run --project azure-ai-chat\AzureAiChat.Api
```

Open `http://localhost:5260`. The development OpenAPI document is at
`http://localhost:5260/openapi/v1.json`.

The chat endpoint limits requests to 10 per minute per client IP and accepts at
most 12 recent messages, with a 2,000-character limit per message. This is a
local demo, not production authentication; add user authentication, HTTPS,
and deployment-specific safeguards before hosting it publicly.
