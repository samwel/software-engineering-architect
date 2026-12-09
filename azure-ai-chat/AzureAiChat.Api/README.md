# AzureAiChat.Api

`AzureAiChat.Api` is a standalone ASP.NET Core 11 application that provides a
small web chat interface backed by an Azure OpenAI chat-model deployment. The
API key stays on the server and is read from .NET User Secrets; it is never
sent to the browser or stored in this repository.

The project serves its UI from `wwwroot` and exposes `POST /api/chat`. It adds
a short system instruction, forwards the recent conversation to the configured
Azure OpenAI deployment, and returns the assistant's reply. It does not read or
write customer data, save chat history, or create Azure resources.

## Features

- Static HTML, CSS, and JavaScript chat UI served by ASP.NET Core.
- Azure OpenAI chat-completions API integration through a typed `HttpClient`.
- Request validation: up to 12 messages, 2,000 characters per message, and
  12,000 characters per conversation.
- Per-client-IP limit of 10 chat requests per minute.
- Development OpenAPI document at `/openapi/v1.json`.
- Safe error responses for invalid requests, missing configuration, upstream
  failures, rate limits, and timeouts.

## Configure and run

From the repository root, initialize User Secrets once if needed:

```powershell
dotnet user-secrets init --project azure-ai-chat\AzureAiChat.Api
```

Set the endpoint, deployment name, and API key for your Azure OpenAI resource:

```powershell
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://<resource>.openai.azure.com/" --project azure-ai-chat\AzureAiChat.Api
dotnet user-secrets set "AzureOpenAI:Deployment" "<your-deployment-name>" --project azure-ai-chat\AzureAiChat.Api
dotnet user-secrets set "AzureOpenAI:ApiKey" "<your-api-key>" --project azure-ai-chat\AzureAiChat.Api
dotnet run --project azure-ai-chat\AzureAiChat.Api
```

Open `http://localhost:5260`. See the [standalone app README](../README.md) for
additional setup notes.

## API request

```http
POST /api/chat
Content-Type: application/json

{
  "messages": [
    {
      "role": "user",
      "content": "What is Azure OpenAI?"
    }
  ]
}
```

Successful requests return `{ "message": "..." }`. Invalid requests return
HTTP 400; requests over the limit return HTTP 429. If Azure settings are
missing, the API returns HTTP 503 with setup guidance.

## Security and cost

This is a local demo without user authentication. The rate limit helps control
local usage but is not a substitute for authentication. Add authentication,
HTTPS, and deployment-specific safeguards before hosting the API publicly.
Messages are sent to your configured Azure OpenAI deployment, and model usage
may incur Azure charges.
