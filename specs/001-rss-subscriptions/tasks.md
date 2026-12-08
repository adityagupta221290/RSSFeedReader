# Tasks: RSS Subscription Management

**Input**: Design documents from `/specs/001-rss-subscriptions/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md,
contracts/subscriptions-api.md, quickstart.md

**Tests**: Focused API integration tests are included because the plan and
constitution require verification of subscription behavior.

**Organization**: Tasks are grouped by user story so the MVP can be implemented
and verified as an independent increment.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel with another task in this phase without editing
  the same files or depending on incomplete work.
- **[Story]**: User-story label. Setup, foundational, and polish tasks have no
  story label.
- Every task names the file or project path to create, edit, or verify.

## Phase 1: Setup

**Purpose**: Create the .NET solution and the projects in the implementation
plan.

- [X] T001 Create `RSSFeedReader.sln` and the .NET 10 ASP.NET Core Web API project under `backend/RSSFeedReader.Api/`.
- [X] T002 [P] Create the .NET 10 Blazor WebAssembly project under `frontend/RSSFeedReader.UI/`.
- [X] T003 Add `backend/RSSFeedReader.Api/` and `frontend/RSSFeedReader.UI/` to `RSSFeedReader.sln`, then create `backend/RSSFeedReader.Api.Tests/` with an API project reference and the xUnit plus `Microsoft.AspNetCore.Mvc.Testing` dependencies.

---

## Phase 2: Foundational

**Purpose**: Complete launch configuration and remove framework-template
conflicts before implementing the user story.

- [X] T004 [P] Configure API/frontend launch ports, register a frontend `HttpClient` using the API base URL from configuration, and allow only the frontend's exact local origins in `backend/RSSFeedReader.Api/Program.cs`, `backend/RSSFeedReader.Api/Properties/launchSettings.json`, `frontend/RSSFeedReader.UI/Program.cs`, `frontend/RSSFeedReader.UI/Properties/launchSettings.json`, and `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`.
- [X] T005 [P] Remove template demo pages and their navigation links from `frontend/RSSFeedReader.UI/Pages/`, `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`, and `frontend/RSSFeedReader.UI/Layout/MainLayout.razor`; ensure the subscriptions view is the only page mapped to `/`.

**Checkpoint**: Solution, projects, test dependencies, local configuration, and
UI routes are ready for the independently testable user story.

---

## Phase 3: User Story 1 - Add and View Subscriptions (Priority: P1) — MVP

**Goal**: Let one local user add non-empty values and immediately see every
added value in the subscription list, without fetching feed content.

**Independent Test**: Start with an empty list; add a valid URL, an arbitrary
non-empty value, and a duplicate; verify each addition appears in order.
Submit a blank value and verify the list is unchanged. Restart the API and
verify that the list is empty.

### Tests for User Story 1

- [X] T006 [US1] Write API integration tests in `backend/RSSFeedReader.Api.Tests/SubscriptionApiTests.cs` for the empty GET response, successful POST followed by GET, duplicate entries, arbitrary non-empty values, absent/null/empty/whitespace input rejection, and empty state after a fresh API host; use `data-model.md` → `Subscription.url` as the canonical field rule.

### Implementation for User Story 1

- [X] T007 [US1] Implement the process-local subscription collection in `backend/RSSFeedReader.Api/Subscriptions/SubscriptionStore.cs`, applying the canonical constraints in `data-model.md` → `Subscription.url`.
- [X] T008 [US1] Implement `GET /api/subscriptions` and `POST /api/subscriptions` in `backend/RSSFeedReader.Api/Program.cs` and update `backend/RSSFeedReader.Api/RSSFeedReader.Api.http` according to `contracts/subscriptions-api.md`; return an empty array for an empty list and a client error for absent or blank values, without feed URL validation or feed requests.
- [X] T009 [P] [US1] Implement the subscription input, add action, and ordered list in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`; use the configured local API, show the updated list without reloading, and do not request feed content.

**Checkpoint**: User Story 1 works independently through the UI and API.

---

## Phase 4: Polish and Cross-Cutting Validation

**Purpose**: Verify the MVP against its acceptance scenarios and project
quality gates.

- [X] T010 Run `dotnet test RSSFeedReader.sln` and `dotnet build RSSFeedReader.sln`; fix failures in the relevant API, test, or frontend project paths.
- [X] T011 Follow `specs/001-rss-subscriptions/quickstart.md` to verify the local add/list flow, restart behavior, API/frontend port and CORS alignment, unique root route, and absence of feed requests.

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies. T001 and T002 can start in parallel;
  T003 requires both projects.
- **Foundational (Phase 2)**: Depends on Setup. T004 and T005 can run in
  parallel after the API and UI projects exist.
- **User Story 1 (Phase 3)**: Depends on Setup and Foundational completion.
  Write T006 before implementation. T007 and T009 can then proceed in parallel;
  T008 depends on T007.
- **Polish (Phase 4)**: Depends on all User Story 1 implementation tasks.
  Complete T010 before the manual end-to-end verification in T011.

### User Story Dependencies

- **User Story 1 (P1)**: Starts after the shared setup and foundational tasks;
  it has no dependency on another user story.

### Parallel Opportunities

- T001 and T002 create separate projects and may run in parallel.
- T004 and T005 edit separate backend configuration and frontend template
  files and may run in parallel after setup.
- After T006 establishes the contract tests, T007 and T009 may proceed in
  parallel because they edit backend state and the frontend page separately.

### Parallel Example: User Story 1

```text
After T006 and Phase 2:
Task: T007 - implement backend subscription collection
Task: T009 - implement frontend add/list page

Then complete T008 after T007, followed by T010 and T011.
```

## Implementation Strategy

### MVP First

1. Complete Phase 1 project setup.
2. Complete Phase 2 configuration and route cleanup.
3. Write the failing API behavior tests in T006.
4. Implement the collection, endpoints, and UI for User Story 1.
5. Run the solution tests/build and validate the quickstart scenarios.

This feature has one user story, so the complete User Story 1 is the MVP. Feed
retrieval, parsing, persistence, removal, URL syntax validation, and background
polling remain out of scope.

## Notes

- Each task has a sequential ID, checkbox, required story label where
  applicable, and concrete file/project paths.
- `[P]` is used only for tasks that can proceed independently without
  conflicting file edits.
- The test-first sequence is limited to the API behavior tests required by
  the plan and constitution; no separate UI test framework is introduced.
