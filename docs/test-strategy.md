# FiARouter Test Strategy

## Objective

Tests should prove routing correctness, safe failure behavior, stable public contracts, and provider isolation without requiring real API keys or live network access.

Coverage is supporting evidence. Target at least 80% meaningful coverage for new or changed code when tooling supports it, with higher attention to routing, fallback, cost, validation, and security-sensitive branches.

## Unit Tests

Cover deterministic behavior directly:

- `cheap` favors the least expensive eligible model.
- `best` favors higher quality.
- `balanced` uses all documented factors and deterministic tie-breaking.
- `auto` uses request/catalog characteristics without invoking an LLM router.
- Disabled or incompatible models are excluded.
- Explicit supported models are honored.
- Unknown/disabled explicit models fail with a stable error.
- Cost estimation handles input/output pricing and missing usage safely.
- Routing decisions contain useful reasons without sensitive input.
- Invalid modes and invalid configuration are rejected.

## Use-Case Tests

Test orchestration with deterministic provider fakes:

- Initial selection is called once.
- Transient failure advances to the next eligible candidate.
- Non-transient failures follow the documented policy.
- A failed candidate is not selected repeatedly.
- Maximum attempts are respected.
- Cancellation propagates.
- Success returns selected provider/model, usage, latency, estimated cost, and fallback count when available.
- Exhausted candidates return a stable, safe failure.

## API Integration Tests

Host the API in memory with test configuration and fake providers. Verify:

- `POST /v1/chat/completions` request/response serialization for the supported subset.
- Virtual and explicit model behavior.
- Validation and consistent error responses.
- `GET /v1/models` exposes only intended enabled/virtual models.
- `GET /health` reports the application state without leaking secrets.
- DI registrations and configuration validation succeed/fail as expected.
- Cancellation and request limits reach the application boundary.

## Provider Adapter Tests

Use a fake `HttpMessageHandler` or equivalent transport. Do not call live providers in the default test suite.

Verify:

- Internal requests map to provider-specific JSON correctly.
- Provider responses map back to provider-neutral models.
- Usage fields and missing optional fields are handled.
- Provider error/status categories are normalized.
- Authorization headers are applied at runtime but never included in errors or logs.
- Malformed and partial responses fail safely.

Optional live-provider smoke tests must be explicitly enabled, require user-supplied secrets, and never run in the normal CI path.

## Contract And Architecture Checks

- Snapshot or schema assertions may protect the supported OpenAI-compatible JSON subset, but important behavior must also have explicit assertions.
- Project-reference tests or build checks enforce that Core has no outer references and Routing does not reference Providers.
- Provider-specific DTO namespaces must not appear in public Core/API contracts.

## Security And Logging Checks

- Repository scans must not find real API keys or committed secret files.
- Tests should verify that representative failures do not expose authorization headers, credentials, or full prompts.
- Logs should use structured fields for provider, model, mode, attempt, latency, usage, cost, and failure category.

## Test Data

- Use invented model/provider names and deterministic prices/scores in algorithm tests.
- Centralize builders/fixtures only when they remove meaningful repetition.
- Avoid mocks that mirror implementation details; prefer small fakes for provider and catalog ports.

## Planned Verification Commands

Once the solution exists:

```powershell
dotnet restore
dotnet build --no-restore
dotnet test --no-build
```

Add the repository's coverage command during implementation and record it here. A completed change report must list build, test, coverage, and any manual verification results or justified omissions.
