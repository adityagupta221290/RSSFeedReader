# Subscription API Contract

## Scope

The API supports only adding subscriptions and retrieving the current
subscription list. It does not retrieve or parse feed content. All subscription
state is temporary and belongs to the current backend process.

## `GET /api/subscriptions`

Returns all subscriptions in insertion order. Duplicate URLs are included as
separate entries.

**Success response: `200 OK`**

```json
[
  "https://example.com/feed.xml",
  "https://example.org/rss"
]
```

When there are no subscriptions, the response is an empty JSON array:

```json
[]
```

## `POST /api/subscriptions`

Adds one non-empty URL. The URL is not validated as a feed and is not fetched.

**Request body**

```json
{
  "url": "https://example.com/feed.xml"
}
```

**Success response: `200 OK`**

```json
{
  "url": "https://example.com/feed.xml"
}
```

Each successful request appends an entry, even if the same URL was added
previously.

**Invalid request: `400 Bad Request`**

Return this status when the body is absent, `url` is missing/null, or `url` is
empty or whitespace-only. Do not apply additional URL syntax or feed validity
checks.

## Cross-origin access

The local frontend origin must be allowed to call the API. Keep the allowed
origin synchronized with the frontend's configured launch URL; do not use a
wildcard origin for the local application.
