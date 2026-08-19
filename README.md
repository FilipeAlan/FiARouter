# FiARouter

**One API. Any model. Smart routing.**

FiARouter is a planned provider-agnostic AI/LLM gateway. It will expose one API and select enabled models/providers using understandable rules for cost, quality, latency, availability, context size, capabilities, and caller preferences.

## Current Status

FiARouter is early-stage. This repository currently contains planning and architecture documentation; the production MVP described below has not been implemented yet.

## Planned MVP

- OpenAI-compatible subset at `POST /v1/chat/completions`.
- Virtual models: `fia-auto`, `fia-cheap`, `fia-balanced`, and `fia-best`.
- Explicit supported-model selection.
- Deterministic, explainable model scoring.
- Bounded provider fallback without an LLM-based router.
- Provider-neutral contracts and provider-specific adapters.
- Configurable model catalog, prices, scores, capabilities, and routing weights.
- Structured logs without API keys or full prompts.
- In-memory usage/cost measurements; no database in the MVP.
- Health and model information endpoints.

## Architecture

The MVP is a modular monolith with ports and adapters. It uses separate projects where compile-time boundaries protect the routing engine from provider and HTTP details.

```text
Api ───────► Routing ───────► Core
 │                          ▲
 └────────► Providers ──────┘
```

Patterns are selected from current requirements. CQRS, MediatR, Repository, UnitOfWork, event sourcing, message brokers, and microservices are intentionally excluded from the MVP.

See:

- [Architecture decisions](docs/architecture.md)
- [Test strategy](docs/test-strategy.md)
- [Initial implementation brief](docs/initial-implementation.md)

## Planned Technology

- .NET 10 and C#.
- ASP.NET Core Minimal API.
- Built-in dependency injection.
- `HttpClientFactory`.
- `System.Text.Json`.
- Strongly typed configuration.
- Structured logging.
- Automated unit and boundary tests that require no real provider keys.

## Security

Provider credentials must come from environment variables or .NET User Secrets. Real credentials must never be committed or written to source, tests, README files, application settings, logs, or example requests.

## License

Non-commercial use is governed by the official [PolyForm Noncommercial License 1.0.0](LICENSE). Commercial licensing is available separately from the copyright holder, Filipe Alan Elias.
