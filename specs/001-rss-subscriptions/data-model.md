# Data Model: RSS Subscription Management

## Subscription

Represents one feed URL entered by the local user.

| Field | Type | Constraints |
|---|---|---|
| url | String | Must contain a non-whitespace value; preserve the entered value without feed URL validation. |

### Collection behavior

- The collection starts empty when the application starts.
- Each successful add appends one subscription; repeated URLs are distinct entries.
- Entries are returned and displayed in the order they were added.
- Collection state is temporary and is lost when the backend application stops.
- The MVP stores no feed items, metadata, read state, or user identity.

### State transitions

`Empty or populated list` + `add non-empty URL` -> `same list with one appended subscription`

`Empty or populated list` + `add empty/whitespace value` -> `unchanged list`

`Backend stops and starts` -> `empty list`
