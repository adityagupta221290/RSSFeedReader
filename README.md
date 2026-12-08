# RSS Feed Reader

A minimal RSS/Atom reader MVP for managing feed subscriptions. You can add and
list subscription URLs; this version does not fetch or display feed content.
Subscriptions are stored in memory and are cleared when the API restarts.

## Prerequisites

- .NET SDK 10.0 or later
- A modern web browser
- Git, if cloning the repository

Check that the .NET SDK is installed:

```sh
dotnet --version
```

## Get the code

If you have not already opened the project locally:

```sh
git clone https://github.com/adityagupta221290/RSSFeedReader.git
cd RSSFeedReader
```

Run the commands below from the repository root.

## Restore, build, and test

On the first run, restore dependencies, build the solution, and run the API
tests:

```sh
dotnet restore RSSFeedReader.sln
dotnet build RSSFeedReader.sln
dotnet test RSSFeedReader.sln
```

The test suite should pass before you start manual testing.

## Launch the app

Run the API and UI in separate terminals. Keep both terminals open while using
the app.

**Terminal 1 — API:**

```sh
dotnet run --project backend/RSSFeedReader.Api
```

The API uses `http://localhost:5151` with the development launch profile.

**Terminal 2 — UI:**

```sh
dotnet run --project frontend/RSSFeedReader.UI
```

Open **http://localhost:5213/** in your browser. If the UI prints a different
local URL, open that URL instead. The UI and API launch profiles and CORS
configuration are set up for these local development ports.

## First manual test

1. Open the subscription page and confirm the list is empty.
2. Enter `https://example.com/feed.xml` and submit. Confirm the URL appears
   immediately without reloading the page.
3. Add `https://example.org/another-feed.xml`. Confirm both entries remain
   visible in insertion order.
4. Add `https://example.com/feed.xml` again. Confirm the duplicate appears as
   a separate entry.
5. Submit an empty or whitespace-only value. Confirm the list does not change
   and a validation warning appears.
6. Submit a non-empty invalid value such as `not a feed URL`. Confirm it is
   listed. The MVP accepts non-empty values and does not fetch or parse feeds.
7. Stop the API with **Ctrl+C** in its terminal, then start it again with the
   API command above. Refresh the browser and confirm the list is empty; data
   is temporary and held in API memory.

## Optional API checks

With the API running, use another terminal to check the empty list:

```sh
curl -i http://localhost:5151/api/subscriptions
```

Expect `200 OK` and an empty JSON array (`[]`) before adding any subscriptions.

Add a subscription:

```sh
curl -i -X POST http://localhost:5151/api/subscriptions \
  -H 'Content-Type: application/json' \
  -d '{"url":"https://example.com/feed.xml"}'
```

Expect `200 OK` and a JSON response containing the added subscription.

Check that a blank URL is rejected:

```sh
curl -i -X POST http://localhost:5151/api/subscriptions \
  -H 'Content-Type: application/json' \
  -d '{"url":" "}'
```

Expect `400 Bad Request`.

## Project documentation

- [MVP specification](specs/001-rss-subscriptions/spec.md)
- [Implementation plan](specs/001-rss-subscriptions/plan.md)
- [Task list](specs/001-rss-subscriptions/tasks.md)
- [Detailed quickstart](specs/001-rss-subscriptions/quickstart.md)
