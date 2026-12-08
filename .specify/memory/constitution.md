<!--
Sync Impact Report
Version change: template (unratified) -> 1.0.0
Modified principles: None; initial project-specific principles established.
Added sections: Technical and Scope Constraints; Development Workflow and Quality Gates.
Removed sections: None.
Follow-up TODOs: None.
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security Is a Release Requirement
Never commit credentials, secrets, or private configuration. Do not log full
user-supplied feed URLs, which may contain sensitive query parameters. The MVP
must not fetch or parse feeds. Before adding feed fetching, define and test an
outbound URL and redirect policy that blocks loopback, private, link-local, and
cloud metadata destinations; restrict schemes to HTTP and HTTPS; and bound
request time and response size. Render feed content as text unless a separately
reviewed sanitization approach is implemented.

### II. Maintain Clear Responsibilities
Keep subscription API and data management in the ASP.NET Core Web API, and
subscription interaction and presentation in the Blazor WebAssembly frontend.
Keep configuration outside source code where the environment can vary, and
document configuration that must agree across projects, including API URLs,
ports, and CORS origins. Add abstractions only when they clarify a real
responsibility or support a required behavior.

### III. Verify Behavior and Build Quality
For changes to subscription behavior, provide focused tests for adding a
subscription and returning the updated list at the affected API or UI boundary.
Before considering a change complete, build the affected projects and run
relevant tests. Resolve build failures, test failures, and runtime errors caused
by the change; do not treat a successful build alone as proof of correct
behavior.

### IV. Deliver the Agreed MVP Before Extensions
The MVP supports adding a feed URL and displaying the subscription list. Keep
MVP subscriptions in memory. Do not add feed fetching, parsing, URL validation,
persistence, removal, or background polling to MVP work; those are deferred
unless the scope is explicitly amended. Keep the interface simple and implement
only behavior required by the agreed scope.

### V. Keep the Application Runnable and Cross-Platform
The solution must remain buildable and runnable on Windows, macOS, and Linux
using the selected ASP.NET Core Web API and Blazor WebAssembly stack. Keep
frontend and backend launch configuration, API base URL, and CORS origins
consistent. When initializing from framework templates, remove demo pages and
navigation that conflict with application routes, and verify that only one page
owns each route.

## Technical and Scope Constraints

- The backend is an ASP.NET Core Web API; the frontend is a Blazor WebAssembly
  application.
- The MVP exposes operations to add subscriptions and retrieve the
  subscription list, using in-memory storage.
- Feed retrieval and item display belong to a separately scoped Extended-MVP.
  That phase may add manual refresh and basic error messages, but not background
  polling unless separately approved.
- Keep local frontend/backend ports, the configured API base URL, and allowed
  CORS origins aligned. Do not hardcode environment-specific API endpoints in
  application logic.

## Development Workflow and Quality Gates

- Use the stakeholder documents and approved specification to determine scope;
  resolve conflicts by clarifying the requirements rather than silently
  expanding the MVP.
- For each change, verify the affected project builds and run its relevant
  tests. Exercise the user-visible add-and-list flow when changing that flow.
- Before UI feature work based on a framework template, remove conflicting
  demo pages and links, verify route uniqueness, and run a clean build.
- Before testing locally, verify that both applications start, the frontend
  targets the running API, CORS allows the frontend origin, and the browser
  reports no connection errors.
- Review changes for exposed secrets, scope creep, unnecessary complexity, and
  mismatched ports or origins.

## Governance

This constitution governs project specifications, plans, implementation, and
reviews. Amend it when project scope or engineering constraints change; record
the rationale and update affected specifications or plans in the corresponding
workflow. Constitution changes require review against the stakeholder goals
before they are treated as approved project policy.

Use semantic versioning for this document: MAJOR for incompatible changes to
governance or existing principles, MINOR for new principles or materially
expanded requirements, and PATCH for clarifications that do not change intent.
Every implementation review must check relevant changes against these
principles and quality gates. Any exception must be explicit, justified, and
approved with the change.

**Version**: 1.0.0 | **Ratified**: 2026-12-08 | **Last Amended**: 2026-12-08
