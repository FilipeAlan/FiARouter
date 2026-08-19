# FiARouter Architecture

## Status

This document records the intended MVP architecture. It must be updated to match the code as implementation decisions change.

## Selected Profile

FiARouter starts as a **production modular monolith** with ports and adapters.

One deployable API is simpler to build, test, and operate than distributed services. Separate .NET projects are justified for the provider boundary and deterministic routing engine because those boundaries have independent reasons to change and benefit from compile-time dependency enforcement.

Microservices are not justified by possible future size. They will be reconsidered only if measured scaling, fault isolation, security, deployment, or team ownership requirements demand independent services.

## Goals

- Keep provider SDKs and DTOs outside provider-neutral contracts.
- Keep routing deterministic, explainable, and testable without network access.
- Add providers without changing the routing engine.
- Bound fallback attempts and make degraded behavior observable.
- Keep changing prices, model metadata, and routing weights in validated configuration.
- Avoid speculative persistence, messaging, and domain abstractions.

## Planned Projects

```text
src/
  FiARouter.Api/
  FiARouter.Core/
  FiARouter.Routing/
  FiARouter.Providers/
tests/
  FiARouter.Tests/
```

### FiARouter.Api

- Minimal API endpoints and public HTTP contracts.
- Request validation and response/error mapping.
- Configuration binding and validation.
- Composition root and module registration.
- Request-level logging and middleware when needed.

The API does not own routing decisions or expose provider-specific DTOs.

### FiARouter.Core

- Provider-neutral request/response models.
- Model catalog metadata and capabilities.
- Provider and routing ports.
- Usage, cost, error, and routing-decision models.
- Small shared primitives such as `Result<T>` only when used across boundaries.

Core does not reference ASP.NET Core, provider implementations, or the routing project.

### FiARouter.Routing

- Manual and virtual-model resolution.
- Eligibility filters and deterministic scoring.
- Cost estimation.
- Bounded fallback orchestration.
- Explainable routing decisions.

Routing depends on Core abstractions, not concrete provider implementations.

### FiARouter.Providers

- Provider-specific HTTP clients and DTOs.
- Translation between provider contracts and Core models.
- Provider registration extensions.
- Provider response/error normalization.

Provider credentials remain in runtime configuration. Provider-specific types do not escape this project.

### FiARouter.Tests

One test project is sufficient for the MVP. Tests can be grouped by unit, use case, integration, adapter, contract, and architecture responsibility. Split test projects later only if dependency isolation or execution time warrants it.

## Dependency Direction

```text
FiARouter.Api
  ├── FiARouter.Routing
  │     └── FiARouter.Core
  └── FiARouter.Providers
        └── FiARouter.Core
```

The API references Providers only at the composition root so it can register concrete adapters. Routing never references Providers. Core references none of the other FiARouter projects. Cyclic project references are forbidden.

## Pattern Decisions

| Pattern or practice | Status | Reason now | Reconsider when | Verification |
|---|---|---|---|---|
| SOLID | Adapt | Apply cohesion, dependency inversion, and interface segregation around real boundaries | Repeated coupling identifies a missing boundary | Review plus focused tests |
| Built-in DI | Use | Providers, catalog, routing, clock/time, and configuration have runtime composition needs | Not applicable | Composition integration tests |
| DI registration extensions | Use | `AddFiARouterRouting` and provider registration keep the composition root readable | Registrations are too small to justify modules | Startup test |
| Structured logging | Use | Selection, latency, fallback, failure, tokens, and cost must be diagnosable | Add metrics/tracing when operating the service | Log assertions where useful; security review |
| Typed configuration | Use | Catalog, routing weights, limits, and provider settings vary by environment | Dynamic control plane is required | Configuration validation tests |
| `Result<T>` | Adapt | Expected provider/routing failures need stable codes without using exceptions as normal flow | The model becomes boilerplate or conflicts with public contracts | Success/failure branch tests |
| Ports and adapters | Use | LLM providers are external, unreliable, and vendor-specific | Always relevant while multiple providers exist | Deterministic fakes and adapter tests |
| Strategy | Adapt | Routing modes express different priorities | Use separate strategy classes only when algorithms, not just weights, diverge | Mode scoring tests |
| Factory | Defer | DI plus a provider registry should resolve providers/models | Construction becomes runtime-dependent and cannot remain in registration | Provider-resolution tests |
| Decorator | Defer | Framework pipelines can initially handle logging/resilience | Multiple provider implementations need identical wrapping behavior | Wrapper and integration tests |
| Vertical slices | Adapt | Endpoint, use case, routing behavior, and tests should evolve together | Do not duplicate stable Core/provider contracts per feature | Slice-level tests |
| Clean/Onion/Hexagonal | Adapt | Use their shared inward dependency rule and ports/adapters vocabulary | Never stack them as separate architectural layers | Project-reference checks |
| DDD strategic language | Adapt | Model, provider, capability, routing decision, fallback, and usage are domain terms | Add bounded contexts only if capabilities gain independent language/ownership | Naming and architecture review |
| DDD tactical patterns | Do not use | The MVP does not currently need aggregates, repositories, or domain events | Stateful business invariants and lifecycles emerge | Domain tests if introduced |
| CQRS | Do not use | Read/write model separation adds no value to the current endpoints | Read and write workflows diverge materially | Use-case tests |
| MediatR/mediator | Do not use | Direct DI and explicit calls are clearer for the small use-case set | A real dispatch pipeline has several consumers/behaviors | Pipeline tests if introduced |
| Repository | Do not use | The MVP has no persistence store | Persistent aggregate or focused read access is introduced | Persistence integration tests |
| UnitOfWork | Do not use | There are no database transactions | Multiple persistent writes require atomic commit/rollback | Transaction integration tests |
| Cache | Defer | No measured repeated-read bottleneck or invalidation policy exists | Catalog/provider data becomes expensive and staleness is defined | Expiry/invalidation tests |
| Retry and timeout | Use | Network dependencies can be slow or transiently unavailable | Tune from provider behavior and measurements | Deterministic resilience tests |
| Fallback | Use | Selecting another eligible provider/model is a core feature | Policy becomes health/history-aware | Ordering and attempt-limit tests |
| Circuit breaker | Defer | MVP traffic and failure thresholds are unknown | Repeated failures amplify outages in operation | State-transition integration tests |
| Event sourcing | Do not use | Routing does not require event history as the source of truth | Only a true temporal reconstruction requirement can trigger it | Event/rebuild tests if introduced |
| Outbox and Saga | Do not use | No database/message broker/distributed transaction exists | Reliable messaging or cross-service workflows are introduced | Failure-recovery integration tests |
| Microservices | Do not use | One deployable system meets current ownership and scaling needs | Independent deployment, scaling, isolation, or ownership is measured | Contract, operational, and end-to-end tests |

## Routing Shape

The catalog filters models by enabled state, requested capabilities, context constraints, and availability. Manual supported-model requests are honored directly. Virtual models map to a routing mode.

For automatic selection, the routing engine calculates deterministic scores from configured values. Modes may initially differ by weights:

- `cheap`: cost dominates.
- `balanced`: cost, quality, and speed contribute materially.
- `best`: quality dominates while eligibility still applies.
- `auto`: uses request characteristics and catalog metadata without asking another LLM to choose.

The routing decision includes the chosen provider/model, mode, score inputs, and a human-readable reason. It must not expose secrets or sensitive prompt content.

## Failure And Fallback

- Each provider call has cancellation and a bounded timeout.
- Only eligible alternatives may be attempted.
- The same provider/model candidate is not retried indefinitely.
- Maximum attempts come from validated configuration.
- Validation, authentication, and other non-transient failures are not blindly retried.
- Logs record selection, failure category, fallback candidate, attempts, and final outcome without sensitive data.

## Data And Consistency

The MVP keeps catalog configuration and usage measurements in memory. There is no database, repository, UnitOfWork, distributed cache, broker, outbox, or saga.

Persistent usage history will require a separate architecture decision covering data ownership, retention, privacy, query needs, and transaction boundaries.

## Evolution Triggers

Create an ADR before adding any of these:

- Persistent usage or budget enforcement.
- A mediator library or explicit CQRS model.
- Messaging, background processing, or distributed cache.
- A separate control plane/dashboard.
- Independently deployed services.
- Dynamic health/history-based routing.
- Tool calling, streaming, embeddings, or provider capabilities that materially change the core contract.
