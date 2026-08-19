# FiARouter Initial Implementation Brief

## Instruction

Build the production-quality FiARouter MVP described here. Inspect and preserve the repository first, create or modify the required files, restore packages, compile the complete solution, run all tests, and fix failures before finishing.

This brief defines intended scope, not implemented status. `README.md` must only claim behavior that exists. Architecture decisions in `docs/architecture.md` are normative unless implementation evidence requires an ADR and an update to that document.

## Product

**FiARouter — One API. Any model. Smart routing.**

FiARouter is a provider-agnostic AI/LLM gateway. Its long-term goal is to choose models using cost, quality, latency, availability, context size, capabilities, task characteristics, and user-defined policies.

## Technology

Use .NET 10, C#, ASP.NET Core Minimal API, built-in dependency injection, `HttpClientFactory`, `System.Text.Json`, async/await, `CancellationToken`, strongly typed validated configuration, and structured logging.

Avoid unnecessary dependencies. Do not introduce MediatR, AutoMapper, MassTransit, a database framework, message broker, distributed cache, or agent framework for the MVP.

## Solution

```text
FiARouter.sln
src/
  FiARouter.Api/
  FiARouter.Core/
  FiARouter.Routing/
  FiARouter.Providers/
tests/
  FiARouter.Tests/
```

Follow the responsibilities and dependency direction in `docs/architecture.md`. Keep provider-specific DTOs inside Providers. Core must not reference Api, Routing, or Providers; Routing must not reference concrete providers.

## Required API

### Chat completions

Expose the useful MVP subset of:

```http
POST /v1/chat/completions
```

Accept model, messages, optional temperature, and routing mode where applicable. Support system, user, and assistant roles.

Return a consistent response with content, selected provider/model, token usage when available, and appropriate routing information. Do not attempt to clone the entire OpenAI API or leak provider-specific details.

### Models

Expose:

```http
GET /v1/models
```

Include enabled concrete models as appropriate and these virtual models:

- `fia-auto`
- `fia-cheap`
- `fia-balanced`
- `fia-best`

### Health

Expose:

```http
GET /health
```

Report that FiARouter is running. Preserve a clean extension point for provider health without implementing a complex health subsystem now.

## Provider Boundary

Define a provider-neutral asynchronous port using Core request/response models and cancellation. The exact contract may improve on this conceptual shape:

```csharp
public interface ILlmProvider
{
    string Name { get; }

    Task<ChatResponse> ChatAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default);
}
```

Implement one real provider adapter architecture and deterministic fake/test providers. Design registration and contracts so Anthropic, Gemini, OpenRouter, Ollama, and other adapters can be added without modifying the routing engine.

## Core Models

Keep provider-independent models small. Include at least:

- `ChatRequest`
- `ChatMessage`
- `ChatResponse`
- `ModelDefinition`
- `TokenUsage`
- `ProviderResult`
- `RoutingDecision`
- Stable error/result types where recoverable outcomes require them

## Model Catalog And Configuration

The model catalog contains provider, model identifier, enabled state, input/output token prices, context window when known/configured, quality score, speed score, and capabilities.

Prices, model availability, scoring metadata, routing weights, default mode, provider settings, timeouts, and maximum fallback attempts must be configurable and validated. Do not deeply embed frequently changing commercial data in routing logic.

Credentials must come from environment variables or .NET User Secrets. Examples use placeholders only.

## Routing

Support deterministic modes:

- `cheap`: cost has the highest weight.
- `balanced`: cost, quality, and speed all contribute.
- `best`: quality has the highest weight.
- `auto`: request/catalog characteristics influence scoring without calling another LLM.

Filter ineligible models before scoring. Use deterministic tie-breaking. If the caller requests a supported enabled concrete model, honor it; use automatic routing for virtual models.

Return an explainable `RoutingDecision` with mode, selected provider/model, relevant score information, and a safe human-readable reason.

## Fallback And Resilience

On an eligible transient provider failure, select the next eligible provider/model. Bound attempts through validated configuration, avoid repeated candidates and infinite loops, respect cancellation/timeouts, and do not retry non-transient failures blindly.

Log initial selection, score, failure category, fallback, attempts, final outcome, latency, token usage, and estimated cost using structured fields. Never log keys, authorization headers, or complete prompts by default.

## Cost And Usage

Calculate estimated cost from model metadata plus input/output token usage. Track provider, model, tokens, estimated cost, latency, success/failure, and fallback count in memory for the MVP.

Do not add persistence, Repository, or UnitOfWork. Persistent usage history requires a later ADR.

## Explicit Pattern Decisions

- Use/adapt: built-in DI, modular registration extensions, structured logging, typed configuration, `Result<T>` for expected recoverable outcomes, ports/adapters, deterministic policy/strategy, timeout, bounded retry where safe, and fallback.
- Defer: factories beyond DI/registry, decorators beyond framework pipelines, circuit breaker, cache, persistent metrics/history, OpenTelemetry, and dynamic health-based routing.
- Do not use in the MVP: CQRS, MediatR, Repository, UnitOfWork, tactical DDD aggregates/events, event sourcing, outbox, saga, brokers, distributed cache, or microservices.

See `docs/architecture.md` for reasons and reconsideration triggers.

## Security And Repository Hygiene

- Never commit real credentials.
- Do not include secrets in source, tests, README, application settings, examples, or logs.
- Ignore `bin/`, `obj/`, `.vs/`, secret files, user-specific IDE files, and machine-specific output.
- Add modern nullable and implicit-using defaults through `Directory.Build.props` where appropriate.
- Preserve the existing `.git` directory and appropriate existing files.

## Tests

Implement the strategy in `docs/test-strategy.md`. At minimum prove routing priorities, deterministic tie behavior, exclusion of disabled/incompatible models, explicit selection, fallback ordering, maximum attempts, cancellation, cost calculation, explanatory decisions, invalid modes/configuration, API serialization, and provider adapter mapping/error normalization.

Tests must require no real provider credentials or live network access.

## Scope Exclusions

Do not implement a dashboard, authentication system, database, Kubernetes, broker, distributed cache, ML/LLM router, complex agent framework, or speculative abstraction shell.

Future candidates include additional providers, streaming, tool/function calling, embeddings, health monitoring, advanced resilience, rate limiting, budgets, request cost limits, persistent history, dashboard, OpenTelemetry, Docker, benchmarks, and history-informed routing.

## License

Use the official, unmodified PolyForm Noncommercial License 1.0.0 with the required notice:

```text
FiARouter
Copyright © 2026 Filipe Alan Elias
```

Do not invent, paraphrase, or add restrictions to the legal text. If the exact official text cannot be reliably obtained, create `LICENSE_SETUP.md` explaining how to obtain it from the official PolyForm source and do not substitute another license.

The repository includes the official license text in `LICENSE`. Preserve it unmodified, preserve its `Required Notice:` lines, and keep the README statement that commercial licensing is separately available from the copyright holder.

## Completion Gates

Before reporting completion:

1. Inspect and preserve existing files.
2. Restore dependencies.
3. Build the complete solution.
4. Run all tests and coverage tooling.
5. Fix compilation and test failures.
6. Verify project-reference direction and absence of cycles.
7. Check that no secrets were introduced.
8. Review public contracts and README claims against actual implementation.
9. Report created/changed projects, architecture, behavior, test/coverage results, build result, and intentional follow-ups.
