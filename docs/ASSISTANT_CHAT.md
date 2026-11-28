# Assistant conversation

Home and `/assistant` display the same authenticated conversation. Apply the `AssistantConversation` EF migration before starting the API. Chat uses the configured Gemini planner provider; reading history and applying saved cards do not require a provider call.

All paths below are relative to `/api/v1`. The server derives the owner from the bearer token.

| Method and path | Contract |
| --- | --- |
| `GET assistant/messages?limit=30&before=123` | Returns `{ messages, next, available }`. Each page contains turns in chronological order. Pass `next` as `before` to load older turns. `available` describes configuration, not live provider health. |
| `POST assistant/messages` | Body: `{ clientMessageId, text, timeZone, date? }`. `date` defaults to today in the IANA time zone. Returns one turn with both messages and zero or more proposed cards. Retry with the same ID and text after a lost response. |
| `POST assistant/actions/apply` | Body: `{ actionIds: [id] }`. Applies the selected cards in one transaction, returning their final states and task/event IDs. Repeating an already completed action returns those IDs. |
| `POST assistant/actions/{id}/dismiss` | Persists dismissal without modifying tasks or events. |

Turn fields include `id`, `clientMessageId`, `text`, `reply`, `planDate`, `timeZone`, and `actions`. Action kinds are `task`, `event`, and `move`; states are `proposed`, `applied`, and `dismissed`. Render buttons from the action, not from natural-language text. A move and its accompanying meeting share a single card. The shared scheduling service checks the task version and destination availability again at confirmation.

After apply, refresh task, event and planner data. Use `GET planner/day` for actual load, rather than estimating a percentage from reply text. On `409`, reload history and request a fresh preview; on `429`, retry later.
