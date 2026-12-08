# Quickstart: RSS Subscription Management

## Prerequisites

- .NET SDK 10.0 or later
- A modern browser
- The API and frontend projects created according to the implementation plan

## Build and test

From the repository root:

```sh
dotnet restore
dotnet build
dotnet test
```

All commands must complete successfully before the feature is considered
validated.

## Run locally

Use two terminals from the repository root.

Terminal 1 — start the API:

```sh
dotnet run --project backend/RSSFeedReader.Api
```

The local API is expected at `http://localhost:5151` unless its launch
configuration specifies another port.

Terminal 2 — start the UI:

```sh
dotnet run --project frontend/RSSFeedReader.UI
```

Open the frontend URL shown by the command (expected local HTTP port:
`5213`). The frontend API base URL and API CORS allowlist must match these
actual local origins. Update both configurations together if the ports differ.

## Verify the user flow

1. Open the subscription view and verify that the list is empty.
2. Add a non-empty feed URL and verify it appears immediately without reloading.
3. Add a second URL and verify both entries remain visible in insertion order.
4. Add the same URL again and verify a separate entry is displayed.
5. Submit an empty or whitespace-only value and verify the list is unchanged.
6. Add a non-empty value that is not a valid feed URL and verify that it is
   displayed without feed content appearing.
7. Restart the backend and verify that the list is empty again.

## Verify the API contract

With the API running, an empty list returns `[]`:

```sh
curl -i http://localhost:5151/api/subscriptions
```

Adding a subscription returns `200 OK`:

```sh
curl -i -X POST http://localhost:5151/api/subscriptions \
  -H 'Content-Type: application/json' \
  -d '{"url":"https://example.com/feed.xml"}'
```

An empty URL returns `400 Bad Request`:

```sh
curl -i -X POST http://localhost:5151/api/subscriptions \
  -H 'Content-Type: application/json' \
  -d '{"url":" "}'
```

The MVP must not make requests to the entered feed URL.
