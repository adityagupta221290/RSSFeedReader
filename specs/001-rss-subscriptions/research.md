# Research: RSS Subscription Management

## Decisions

### Backend API style

- **Decision**: Use ASP.NET Core Minimal APIs for the two subscription
  operations.
- **Rationale**: Microsoft recommends Minimal APIs for new HTTP API projects
  and documents them as a low-ceremony way to declare routes. This MVP has a
  small, stable surface and does not need controller-specific features.
- **Alternatives considered**: Controller-based API. It is supported, but adds
  structure that is not needed for this small MVP.
- **Source**: [ASP.NET Core APIs overview](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/apis?view=aspnetcore-10.0)

### Frontend-to-backend communication

- **Decision**: The Blazor WebAssembly UI calls the local API using a
  preconfigured `HttpClient`; the API base address comes from frontend
  configuration.
- **Rationale**: Microsoft documents `HttpClient` as the client-side approach
  for calling web APIs from Blazor WebAssembly. Keeping the API address in
  configuration allows the local launch ports to change without changing UI
  behavior.
- **Alternatives considered**: Keep subscription state only in the browser or
  embed API URLs in UI code. The first conflicts with the stakeholder
  backend/API requirement; the second makes port coordination brittle.
- **Source**: [Call a web API from an ASP.NET Core Blazor app](https://learn.microsoft.com/en-us/aspnet/core/blazor/call-web-api?view=aspnetcore-10.0)

### CORS for local development

- **Decision**: Allow only the configured local frontend origin or origins
  needed by the launch profiles.
- **Rationale**: The frontend and backend use different local ports, so the
  browser treats them as different origins. Microsoft notes that CORS relaxes
  the same-origin policy and is not itself a security feature; an explicit
  origin list is preferable to a wildcard.
- **Alternatives considered**: Wildcard origins or disabling browser CORS.
  Neither is necessary for the local frontend/API flow.
- **Source**: [Enable Cross-Origin Requests (CORS) in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-10.0)

### API test approach

- **Decision**: Use xUnit and focused ASP.NET Core integration tests for the
  add/list HTTP behavior, including blank input and duplicates.
- **Rationale**: Microsoft documents test-host integration testing with
  `WebApplicationFactory` and `Microsoft.AspNetCore.Mvc.Testing`. This verifies
  the route contract and request pipeline with a bounded test set. Use the
  quickstart browser flow for the complete UI/API interaction instead of
  introducing a separate UI test framework.
- **Alternatives considered**: Unit tests only, which would not exercise the
  HTTP contract; automated browser tests, which add unnecessary test
  infrastructure for this demonstration MVP.
- **Source**: [Integration tests in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0)

### State and scope

- **Decision**: Keep the subscription collection process-local, append entries
  in order, and clear the collection when the API restarts. Do not fetch,
  parse, or persist feed content.
- **Rationale**: This directly meets the stakeholder's MVP scope and avoids
  introducing database, feed-network, parser, or background-processing
  concerns.
- **Alternatives considered**: Database storage and manual feed refresh are
  explicitly deferred to later phases.
- **Sources**: `StakeholderDocuments/ProjectGoals.md`,
  `StakeholderDocuments/TechStack.md`, and the feature specification.

## Environment

The current workspace provides .NET SDK `10.0.404`. The plan targets .NET 10;
this is within the lab's stated .NET 9.0-or-later prerequisite. The stakeholder
documents specify API port `5151` and frontend port `5213` as local defaults.
The actual launch profiles and CORS origins must agree with the ports selected
during implementation.
