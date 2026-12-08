# Implementation Plan: RSS Subscription Management

**Branch**: `main` | **Date**: 2026-12-08 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-rss-subscriptions/spec.md`

## Summary

Deliver the single-user MVP flow for adding and viewing feed subscriptions.
Use ASP.NET Core Minimal APIs to expose the two operations over a
process-local subscription collection and a Blazor WebAssembly UI to submit
URLs and display the returned list. Keep the API contract small, preserve
insertion order and duplicate entries, reject blank input only, and do not
fetch or parse feeds. Research and detailed decisions are recorded in
[research.md](./research.md).

## Technical Context

**Language/Version**: C# 14 / .NET 10 (SDK 10.0.404 is available; SDK 9.0 or
later satisfies the lab prerequisite)

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly, built-in
`HttpClient`; xUnit and ASP.NET Core integration-test support for API tests

**Storage**: Process-local in-memory subscription collection; it resets when
the API process stops

**Testing**: xUnit focused service/API integration tests; manual browser
verification for the Blazor add-and-list flow

**Target Platform**: Cross-platform local development on Windows, macOS, and
Linux; modern browser for the UI

**Project Type**: Local web application with separate backend and frontend
projects

**Performance Goals**: Each successful add is visible in the list without a
page reload; no throughput or concurrency target is required for a single
local user

**Constraints**: Do not fetch, parse, or display feed content; do not persist
subscriptions after the API stops; accept non-empty values without feed URL
validation; reject empty or whitespace-only values; keep API URL, launch ports,
and CORS origins consistent

**Scale/Scope**: One local user, a simple subscription list, and two API
operations (list and add); feed management and production-scale concerns are
out of scope

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **Security Is a Release Requirement**: PASS. The MVP does not request
  outbound requests to user-provided feed URLs. Avoid logging URL values;
  defer secure outbound-feed policy until a separately scoped fetching
  feature.
- **Maintain Clear Responsibilities**: PASS. The API owns subscription state
  and operations; the UI owns input and presentation. The UI calls only the
  local application API.
- **Verify Behavior and Build Quality**: PASS. Add API tests for append/list
  behavior and blank input; document an end-to-end UI smoke flow.
- **Deliver the Agreed MVP Before Extensions**: PASS. Use transient state; no
  retrieval, parsing, URL syntax validation, persistence, removal, or polling.
- **Keep the Application Runnable and Cross-Platform**: PASS. Use the selected
  cross-platform .NET stack and align configured frontend/API ports and CORS.

No constitution violations or unresolved design blockers are identified.

## Project Structure

### Documentation (this feature)

```text
specs/001-rss-subscriptions/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── subscriptions-api.md
└── tasks.md              # Created later by /speckit.tasks
```

### Source Code (repository root)

```text
RSSFeedReader.sln
backend/
├── RSSFeedReader.Api/
│   ├── Program.cs
│   └── Properties/
│       └── launchSettings.json
└── RSSFeedReader.Api.Tests/
    └── SubscriptionApiTests.cs
frontend/
└── RSSFeedReader.UI/
    ├── Program.cs
    ├── Pages/
    │   └── Subscriptions.razor
    ├── Layout/
    │   └── NavMenu.razor
    └── wwwroot/
        └── appsettings.json
```

**Structure Decision**: Use the split backend/frontend layout described in
`StakeholderDocuments/TechStack.md`. Keep the initial test project beside the
API because its focused automated tests exercise subscription collection and
HTTP contract behavior. The user-facing list flow is also verified in the
browser through the quickstart guide. Remove template demo pages and links that
conflict with the subscriptions page before implementing the UI.

## Design Decisions

- Keep the subscription URL as the only domain value. Accept duplicates as
  separate list entries and preserve insertion order.
- Reject absent, empty, or whitespace-only input; otherwise preserve the
  entered value and do not check whether it identifies a valid feed.
- Expose `GET /api/subscriptions` and `POST /api/subscriptions`; return an empty
  JSON array for an empty list and a client error for blank input.
- Use ASP.NET Core Minimal APIs for the small endpoint surface; use
  `Microsoft.AspNetCore.Mvc.Testing` with xUnit for focused HTTP integration
  coverage.
- Store subscriptions for the lifetime of the API process only. Do not add a
  database, feed client, parser, background service, or persistence layer.
- Read the UI's API base address from configuration. Keep it synchronized with
  API launch settings and the exact local CORS origins.
- Use API-level automated tests and a short manual UI run rather than adding a
  separate frontend test framework for this small MVP.

## Constitution Check (Post-Design)

- **Security**: PASS. No outbound feed requests or feed-content rendering are
  designed; user-entered values are not needed in diagnostic logs.
- **Maintainability**: PASS. API state/contract and UI presentation remain
  separate, with one small collection and no unnecessary persistence layer.
- **Quality**: PASS. API tests cover add/list, duplicates, blank values, and
  process-local behavior; quickstart verifies the full UI-to-API path.
- **MVP scope**: PASS. Design excludes feed fetching, URL validation,
  persistence, removal, and background polling.
- **Cross-platform operation**: PASS. Launch configuration and CORS are
  explicit and coordinated; template route conflicts are included in UI
  setup/verification.
