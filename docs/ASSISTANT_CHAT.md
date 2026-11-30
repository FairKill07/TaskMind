# Assistant conversation

Home and `/assistant` display the same authenticated conversation. Apply the `AssistantConversation` and `AssistantThreads` EF migrations before starting the API. Chat uses the configured Gemini planner provider; reading history and applying saved cards do not require a provider call.

All paths below are relative to `/api/v1`. The server derives the owner from the bearer token.

## Threads

| Method and path | Contract |
| --- | --- |
| `GET assistant/threads` | Returns `[{ id, title, updatedAt }]`, most recently updated first. |
| `POST assistant/threads` | Creates an empty thread and returns `{ id, title, updatedAt }`. |
| `DELETE assistant/threads/{id}` | Deletes the thread with its turns and cards, returns `204`. Tasks and events already created from that chat are **not** deleted. Returns `404` for a thread the user does not own. |

A user can keep several chats. The first user message sets the title to its first 60 characters. Clients remember the selected thread locally; drafts are kept per thread so switching chats never mixes unfinished messages.

Omitting `threadId` in history and message requests targets the legacy account-level thread (the user id), so older clients keep working.

## Messages

| Method and path | Contract |
| --- | --- |
| `GET assistant/messages?limit=30&before=123&threadId=...` | Returns `{ messages, next, available }`. Each page contains turns in chronological order. Pass `next` as `before` to load older turns. `available` describes configuration, not live provider health. |
| `POST assistant/messages` | Body: `{ clientMessageId, text, timeZone, date?, threadId?, replyTo? }`. `date` defaults to today in the IANA time zone. Returns one turn with both messages and zero or more proposed cards. Retry with the same ID and text after a lost response; the same ID with different text returns `409`. Text is limited to 2000 characters. |
| `POST assistant/actions/apply` | Body: `{ actionIds: [id], option? }`. Applies the selected cards in one serializable transaction, returning their final states and task/event IDs. Up to 12 IDs. Repeating an already completed action returns those IDs. |
| `POST assistant/actions/{id}/dismiss` | Persists dismissal without modifying tasks or events. Applied cards cannot be dismissed (`409`). |
| `POST assistant/task-preview` | Body: `{ title, description?, minutes? }`. Refines a task editor draft and returns `{ title, minutes, assumption }`; see below. |

Turn fields include `id`, `clientMessageId`, `text`, `reply`, `planDate`, `timeZone`, and `actions`. Action kinds are `task`, `event`, `move`, `moveAll`, and `add_subtasks`; states are `proposed`, `applied`, and `dismissed`. Render buttons from the action, not from natural-language text. A turn offers at most 12 cards.

A move and its accompanying meeting share a single card. The shared scheduling service checks the task version and destination availability again at confirmation.

## Bulk confirmation

A standalone confirmation message — a simple `yes`, `да`, `ок`, `agree`, `подтверждаю`, or an explicit phrase such as "Confirm all tasks", "Create all tasks", or "Подтверди все задачи" — applies every proposed **task** card from the latest turn in one transaction. Events, `move`/`moveAll`, and `add_subtasks` cards are never confirmed this way; open them individually.

- Include `replyTo` with the id of the turn whose cards are being confirmed. If it is not the latest turn, the server returns `409` so a stale button cannot confirm newer cards.
- The confirmation turn carries no new cards. Retrying with the same `clientMessageId` is idempotent.
- If nothing is pending, the reply says so instead of failing.
- Questions, negations and partial instructions ("create all except X") are not treated as blanket confirmation.

## Subtasks

- A `task` card may carry `subtasks: [{ title }]`. Applying it creates the parent task first and then adds each listed subtask to that task.
- An `add_subtasks` card carries `existingTaskId` and only adds subtasks to that existing task. It never creates another parent task; apply returns the existing task id in `taskId`.
- Both are ordinary proposed cards and are applied through `assistant/actions/apply`. A simple text confirmation does not apply `add_subtasks` cards.

## Cards and group moves

- Task cards carry `estimated: true` when the minutes were inferred and `false` when the user gave an explicit duration. `sourceKey` deduplicates the same activity across turns.
- Cards already offered for the same title, date and time are not offered again. A listed activity that already exists on the target day is skipped.
- A `moveAll` card carries a `batch` when everything fits, or a `conflict` plus `options` when the destination cannot fit all tasks. Options use `mode` `spread` (spread across the following days) or `partial` (move only the tasks that fit). Apply with `{ actionIds, option: "spread" }` or `{ actionIds, option: "partial" }`; a partial move requires explicit consent.
- After a group move the payload keeps the `receipt`: how many tasks moved, how many remain on the source day, and which calendar events were preserved. Show the receipt instead of estimating the result from prose.
- Apply recomputes and compares the batch inside a serializable transaction. If the inputs changed, the server returns `409` and nothing is written; reload history and request a fresh preview.
- On `429` the per-account rate limit was exceeded; retry later.

## Priority, titles and estimates

- An explicit priority in the user's message wins. Otherwise a second pass assigns `High`, `Medium` or `Low` from context, consequences and dependencies — not from keywords alone. A shared day does not make every task urgent, and the model must not invent a deadline to justify a priority.
- Titles are rewritten as concise, capitalized, professional actions in the user's language. Profanity and slang are removed while people, objects and proper names are preserved. Manual task creation and editing reject profanity with `400` and `Use a neutral task title without profanity.`
- Estimates are realistic active-work minutes from 1 to 1440, not a 30-minute default. Explicit durations are preserved. If the scope is implausible or ambiguous after removing abuse — for example an unspecified space flight — the server asks a specific clarification instead of offering a short placeholder card.
- `POST assistant/task-preview` never asks a question. It always returns a usable `{ title, minutes, assumption }`; the assumption states the chosen scope, such as the preparation stage of a multi-day project.

## Task breakdown

`POST ai/task-breakdown` accepts `{ "prompt": "..." }` and returns up to 12 `{ title, minutes, priority }` rows. It uses the same configured AI provider as chat and is read-only: it only proposes subtasks. The client creates the accepted subtasks through the task endpoints after the user chooses them.

## Refresh after applying

After apply, refresh task, event and planner data. Use `GET planner/day` for actual load, rather than estimating a percentage from reply text.
