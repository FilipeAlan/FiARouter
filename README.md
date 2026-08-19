# FiARouter

> **FiARouter — One API. Any model. Smart routing.**

FiARouter is a smart, provider-agnostic LLM router and gateway. It exposes a single OpenAI-compatible API that intelligently routes AI requests to different LLM providers — choosing the right model based on cost, performance, availability, and configurable routing rules.

> ⚠️ **Early-stage project.** This is the initial version (v0.1.0). APIs and architecture may change.

---

## What is FiARouter?

Instead of integrating with each LLM provider individually, FiARouter acts as a single entry point:

```
Your App → FiARouter → OpenAI / Anthropic / Google Gemini / ...
```

You configure once, and FiARouter handles provider selection, fallback, and (in future versions) cost tracking and observability.

---

## Architecture Overview

```
FiARouter.sln

src/
  FiARouter.Api/        — HTTP API, DI, endpoints (ASP.NET Core Minimal API)
  FiARouter.Core/       — Common models, contracts and abstractions
  FiARouter.Routing/    — Rule-based provider selection logic
  FiARouter.Providers/  — Provider implementations (OpenAI, Anthropic, Gemini)

tests/
  FiARouter.Tests/      — Unit tests for routing engine
```

### Project Responsibilities

| Project | Responsibility |
|---|---|
| `FiARouter.Api` | HTTP endpoints, dependency injection, configuration |
| `FiARouter.Core` | Models (`ChatRequest`, `ChatResponse`), contracts (`ILlmProvider`, `IRoutingEngine`) |
| `FiARouter.Routing` | `RuleBasedRoutingEngine` — picks providers based on routing mode |
| `FiARouter.Providers` | `OpenAiProvider`, `AnthropicProvider` (stub), `GeminiProvider` (stub) |
| `FiARouter.Tests` | Unit tests for the routing engine |

---

## How to Run Locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Clone and restore

```bash
git clone https://github.com/FilipeAlan/FiARouter.git
cd FiARouter
dotnet restore
```

### Configure API keys

**Never commit real API keys.** Use environment variables or .NET user secrets:

```bash
# Option 1: Environment variables
export Router__OpenAi__ApiKey="your-openai-api-key"

# Option 2: .NET user secrets (recommended for local dev)
cd src/FiARouter.Api
dotnet user-secrets set "Router:OpenAi:ApiKey" "your-openai-api-key"
```

### Build and run

```bash
dotnet build
dotnet run --project src/FiARouter.Api
```

The API will start on `http://localhost:5000` by default.

### Run tests

```bash
dotnet test
```

---

## API Endpoints

### Health check

```
GET /health
```

Response:
```json
{ "status": "healthy", "version": "0.1.0" }
```

### Chat completions (OpenAI-compatible)

```
POST /v1/chat/completions
```

Request body:
```json
{
  "routingMode": "auto",
  "messages": [
    { "role": "user", "content": "Hello!" }
  ],
  "maxTokens": 256,
  "temperature": 0.7
}
```

Response (OpenAI-compatible shape):
```json
{
  "id": "chatcmpl-...",
  "model": "gpt-4o-mini",
  "provider": "openai",
  "choices": [
    {
      "index": 0,
      "message": { "role": "assistant", "content": "Hello! How can I help?" },
      "finishReason": "stop"
    }
  ],
  "usage": {
    "promptTokens": 10,
    "completionTokens": 15,
    "totalTokens": 25
  }
}
```

---

## Configuration

All configuration lives under the `Router` key in `appsettings.json` (or environment variables / user secrets):

```json
{
  "Router": {
    "DefaultRoutingMode": "auto",
    "OpenAi": {
      "Enabled": true,
      "ApiKey": "",
      "DefaultModel": "gpt-4o-mini",
      "TimeoutSeconds": 60
    },
    "Anthropic": {
      "Enabled": false,
      "ApiKey": "",
      "TimeoutSeconds": 60
    },
    "Gemini": {
      "Enabled": false,
      "ApiKey": "",
      "TimeoutSeconds": 60
    }
  }
}
```

> `ApiKey` fields must **never** be set in `appsettings.json`. Use environment variables or user secrets.

Environment variable override format:
```
Router__OpenAi__ApiKey=sk-...
Router__Anthropic__Enabled=true
```

---

## How Providers Work

Providers implement the `ILlmProvider` interface from `FiARouter.Core`:

```csharp
public interface ILlmProvider
{
    string Name { get; }

    Task<ChatResponse> ChatAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default);
}
```

To add a new provider:
1. Create a class in `FiARouter.Providers` implementing `ILlmProvider`
2. Register it in `ServiceCollectionExtensions`
3. Optionally add it to the routing priority tables in `RuleBasedRoutingEngine`

### Current provider status

| Provider | Status |
|---|---|
| OpenAI | ✅ Implemented |
| Anthropic | 🚧 Stub — not yet implemented |
| Google Gemini | 🚧 Stub — not yet implemented |

---

## Routing Modes

The routing mode controls which provider is tried first. Specify it per-request via the `routingMode` field:

| Mode | Strategy |
|---|---|
| `cheap` | Prioritize lowest estimated cost (OpenAI → Gemini → Anthropic) |
| `balanced` | Balance quality and cost (OpenAI → Anthropic → Gemini) |
| `best` | Prioritize quality (Anthropic → OpenAI → Gemini) |
| `auto` | Automatic selection based on task characteristics (default) |

Fallback is automatic: if the primary provider fails, FiARouter tries the next one in the resolved order.

---

## Fallback Behavior

```
Primary Provider
       ↓ failure
Fallback Provider
       ↓ failure
Next Provider
       ↓ all fail
502 Bad Gateway
```

Provider-specific error details are logged but **not exposed** to API consumers, to avoid leaking internal provider information.

---

## Cost Tracking

The `IRequestTracker` interface records per-request metadata:
- Provider and model used
- Input/output token counts
- Estimated cost (future)
- Latency in milliseconds
- Success/failure status
- Whether fallback was used

The current implementation is **in-memory only**. Persistent storage can be added by implementing `IRequestTracker` with a database backend.

---

## Security Notes

- **API keys are never committed to source control.**
- Use environment variables or .NET user secrets for local development.
- The `appsettings.json` file only contains placeholder configuration with empty `ApiKey` values.
- Provider-specific error messages are logged internally but not returned to API clients.

---

## Current Project Status

| Feature | Status |
|---|---|
| Solution structure | ✅ Done |
| OpenAI provider | ✅ Done |
| Anthropic provider | 🚧 Stub |
| Gemini provider | 🚧 Stub |
| Rule-based routing | ✅ Done |
| Fallback support | ✅ Done |
| In-memory cost tracking | ✅ Done |
| Health endpoint | ✅ Done |
| Unit tests (routing) | ✅ Done |
| Streaming | ❌ Roadmap |
| Persistent storage | ❌ Roadmap |

---

## Roadmap

- [ ] Complete Anthropic provider implementation
- [ ] Complete Google Gemini provider implementation
- [ ] Streaming responses (`text/event-stream`)
- [ ] Tool / function calling support
- [ ] Cost estimation before execution
- [ ] Provider health monitoring
- [ ] Rate limiting
- [ ] Request history and dashboard
- [ ] Model benchmarks and scoring
- [ ] Intelligent / ML-based routing
- [ ] Local model support (Ollama)
- [ ] Docker support
- [ ] OpenTelemetry / observability
- [ ] More LLM providers (Mistral, Cohere, etc.)

---

## License

FiARouter is licensed under the **PolyForm Noncommercial License 1.0.0**.

**Summary (not a legal substitute — see the full [LICENSE](./LICENSE) file):**

- ✅ Free for personal, educational, research, and non-commercial use.
- ❌ Commercial use requires a separate commercial license from the copyright holder.

For commercial licensing inquiries, please contact the copyright holder.

Copyright © 2026 Filipe Alan Elias
