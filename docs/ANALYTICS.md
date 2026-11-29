# Analytics overview

`GET analytics/overview?timeZone=Europe/Kyiv` returns one consistent snapshot for the Analytics screen. The server owns every date boundary, so all clients in the same zone see the same numbers.

| Parameter | Contract |
| --- | --- |
| `timeZone` | Required IANA id. Missing or unknown ids return `400` with `invalid_request`. |
| `now` | Optional ISO timestamp for tests and demos. Defaults to the current server time. |

Requires a bearer token. The response is scoped to the authenticated user.

## Periods

- History: `today-6 .. today` in the requested zone (7 days, including today).
- Forecast: `today .. today+6` (7 days, including today).

There is no period switch: the screen always describes the last week and the coming week.

## Response

```json
{
  "period": { "start": "2026-11-23", "end": "2026-11-29",
              "forecastStart": "2026-11-29", "forecastEnd": "2026-12-05" },
  "summary": { "createdTasks": 29, "completedCreatedTasks": 8, "completionRate": 27.6,
               "completedTasks": 8, "averageEstimatedMinutes": 361,
               "completedWithEstimate": 1, "overdueTasks": 5 },
  "completionByDay": [ { "date": "2026-11-23", "completed": 0 } ],
  "upcomingLoad": [ { "date": "2026-11-29", "loadPercent": 3, "capacityMinutes": 130,
                      "busyMinutes": 4, "freeMinutes": 126,
                      "unscheduledTasks": 0, "isToday": true } ],
  "categories": [ { "name": "Development", "color": "Green", "count": 2, "percent": 25 } ]
}
```

### Summary

| Field | Meaning |
| --- | --- |
| `createdTasks` | Tasks created inside the history window. |
| `completedCreatedTasks` | Those created tasks that are currently `Done`. |
| `completionRate` | `100 * completedCreatedTasks / createdTasks`, rounded to one decimal. `null` when nothing was created. |
| `completedTasks` | Tasks whose `CompletedAt` falls inside the history window, regardless of when they were created. |
| `averageEstimatedMinutes` | Mean estimate of completed tasks that have one, rounded to whole minutes. `null` when none has an estimate. |
| `completedWithEstimate` | How many completed tasks contributed to the average. |
| `overdueTasks` | All incomplete tasks (`Todo`, `InProgress`, `Review`) whose `DueAt` is in the past. |

### `completionByDay`

Seven entries, one per history day. Each completed task is counted once on the local date of its `CompletedAt`, so the sum always equals `completedTasks`. Editing a task after completion does not move it to another day.

### `upcomingLoad`

Seven entries for the forecast window. Values come from the same Planner computation as `planner/day`:

- `capacityMinutes` — working time in the day. For today it is the remaining working time from now, not the full working day.
- `busyMinutes` / `freeMinutes` — planned load and the space left inside that capacity; for today both describe the remaining working time.
- `loadPercent` — integer share of capacity that is busy.
- `unscheduledTasks` — Planner tasks that could not fit; the screen marks these days.
- `isToday` — true for the first forecast day.

### `categories`

Completed tasks from the history window grouped by category, including `Uncategorized`. `percent` values are integers that sum to 100 whenever at least one task was completed; the largest remainder receives the rounding difference. `color` is the stored category color and may be a CSS name such as `Green` or a hex string, so clients must handle both.

## Frontend notes

- The page requests the browser's IANA zone via `Intl.DateTimeFormat().resolvedOptions().timeZone`.
- The Analytics screen is authenticated and refreshes when task or event mutations invalidate the `Analytics` tag.
- Each forecast bar links to `/planner?date=YYYY-MM-DD`.
