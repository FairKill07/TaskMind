# TaskMind Planner API Examples

## Пример ответа GET /api/v1/planner/day

```json
{
  "date": "2026-12-02",
  "timeZone": "Europe/Kyiv",
  "calculatedAt": "2026-12-02T08:00:00+02:00",
  "planVersion": "a3f5b8c2d1e4f7a9b0c3d6e8f1a2b4c5d7e9f0a1b2c3d4e5f6a7b8c9d0e1f2a3",
  "allDayEvents": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "date": "2026-12-02",
      "title": "Company Holiday",
      "color": "#FF5733"
    }
  ],
  "blocks": [
    {
      "kind": "task",
      "sourceId": "123e4567-e89b-12d3-a456-426614174000",
      "startMinute": 540,
      "endMinute": 600,
      "title": "Review pull requests",
      "priority": "High",
      "category": {
        "id": "cat-123",
        "name": "Development",
        "color": "#00FF00"
      },
      "usesDefaultEstimate": false,
      "color": null,
      "hasConflict": null
    },
    {
      "kind": "event",
      "sourceId": "event-456",
      "startMinute": 600,
      "endMinute": 660,
      "title": "Team standup",
      "priority": null,
      "category": null,
      "usesDefaultEstimate": null,
      "color": "#0000FF",
      "hasConflict": false
    },
    {
      "kind": "task",
      "sourceId": "task-789",
      "startMinute": 660,
      "endMinute": 750,
      "title": "Implement user authentication",
      "priority": "High",
      "category": {
        "id": "cat-456",
        "name": "Backend",
        "color": "#6366F1"
      },
      "usesDefaultEstimate": false,
      "color": null,
      "hasConflict": null
    },
    {
      "kind": "break",
      "sourceId": null,
      "startMinute": 750,
      "endMinute": 760,
      "title": "Break",
      "priority": null,
      "category": null,
      "usesDefaultEstimate": null,
      "color": null,
      "hasConflict": null
    },
    {
      "kind": "task",
      "sourceId": "task-101",
      "startMinute": 760,
      "endMinute": 790,
      "title": "Write documentation",
      "priority": "Medium",
      "category": null,
      "usesDefaultEstimate": true,
      "color": null,
      "hasConflict": null
    }
  ],
  "freeWindows": [
    {
      "startMinute": 790,
      "endMinute": 1080
    }
  ],
  "unscheduled": [
    {
      "taskId": "task-unfit",
      "title": "Refactor legacy module",
      "requiredMinutes": 300,
      "usesDefaultEstimate": false,
      "reason": "no_continuous_window",
      "largestFreeWindowMinutes": 290
    }
  ],
  "metrics": {
    "capacityMinutes": 540,
    "freeMinutes": 290,
    "scheduledTaskCount": 3,
    "loadPercent": 46
  }
}
```

**Расшифровка:**
- `startMinute: 540` = 09:00 (540 минут от полуночи)
- `endMinute: 600` = 10:00
- `loadPercent: 46` = (540 - 290) / 540 × 100 = 46%

---

## Пример ответа POST /api/v1/planner/assistant (analyze)

```json
{
  "basePlanVersion": "a3f5b8c2d1e4f7a9b0c3d6e8f1a2b4c5d7e9f0a1b2c3d4e5f6a7b8c9d0e1f2a3",
  "outcome": "analysis",
  "summary": "The day has 540 available minutes, 290 free minutes and a 46% load. 3 tasks are scheduled and 1 did not fit.",
  "insights": [
    {
      "type": "load",
      "message": "The day is 46% loaded: 540 available minutes, 290 free.",
      "taskIds": null,
      "eventIds": null
    },
    {
      "type": "unscheduled",
      "message": "\"Refactor legacy module\" did not fit: there is no continuous free window, even with the required break. The largest free window is 290 minutes.",
      "taskIds": ["task-unfit"],
      "eventIds": null
    },
    {
      "type": "estimate",
      "message": "\"Write documentation\" uses the default 30-minute estimate.",
      "taskIds": ["task-101"],
      "eventIds": null
    },
    {
      "type": "general",
      "message": "This is a mock response. The base plan was returned unchanged.",
      "taskIds": [],
      "eventIds": []
    }
  ],
  "changes": [],
  "proposedPlan": null
}
```

---

## Пример ответа POST /api/v1/planner/assistant (suggest - no_change)

```json
{
  "basePlanVersion": "a3f5b8c2d1e4f7a9b0c3d6e8f1a2b4c5d7e9f0a1b2c3d4e5f6a7b8c9d0e1f2a3",
  "outcome": "no_change",
  "summary": "The requested change does not alter the plan.",
  "insights": [
    {
      "type": "general",
      "message": "This is a mock response. The base plan was returned unchanged.",
      "taskIds": [],
      "eventIds": []
    }
  ],
  "changes": [],
  "proposedPlan": null
}
```

---

## Пример ответа POST /api/v1/planner/assistant (suggest - proposal)

**Запрос:**
```json
{
  "mode": "suggest",
  "instruction": "Move high-priority tasks to the morning"
}
```

**Ответ:**
```json
{
  "basePlanVersion": "a3f5b8c2d1e4f7a9b0c3d6e8f1a2b4c5d7e9f0a1b2c3d4e5f6a7b8c9d0e1f2a3",
  "outcome": "proposal",
  "summary": "The assistant changed 2 task placement(s): 2 moved, 0 dropped, 0 added.",
  "insights": [
    {
      "type": "preference",
      "message": "High-priority tasks have been moved to the morning as requested.",
      "taskIds": ["task-123", "task-789"],
      "eventIds": null
    }
  ],
  "changes": [
    {
      "taskId": "task-123",
      "from": {
        "startMinute": 540,
        "endMinute": 600
      },
      "to": {
        "startMinute": 540,
        "endMinute": 600
      },
      "reason": "Task is already in the morning."
    },
    {
      "taskId": "task-789",
      "from": {
        "startMinute": 660,
        "endMinute": 750
      },
      "to": {
        "startMinute": 600,
        "endMinute": 690
      },
      "reason": "Moved to earlier time slot as requested."
    }
  ],
  "proposedPlan": {
    "date": "2026-12-02",
    "timeZone": "Europe/Kyiv",
    "calculatedAt": "2026-12-02T08:00:00+02:00",
    "planVersion": "a3f5b8c2d1e4f7a9b0c3d6e8f1a2b4c5d7e9f0a1b2c3d4e5f6a7b8c9d0e1f2a3",
    "allDayEvents": [],
    "blocks": [
      "... предложенный план ..."
    ],
    "freeWindows": [],
    "unscheduled": [],
    "metrics": {
      "capacityMinutes": 540,
      "freeMinutes": 250,
      "scheduledTaskCount": 3,
      "loadPercent": 54
    }
  }
}
```

---

## Пример ошибок

### 400 Bad Request - invalid_request
```json
{
  "type": "https://taskmind.com/errors/invalid_request",
  "title": "Invalid Request",
  "status": 400,
  "detail": "mode is required and must be 'analyze' or 'suggest'.",
  "instance": "/api/v1/planner/assistant"
}
```

### 401 Unauthorized
```json
{
  "type": "https://taskmind.com/errors/unauthorized",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Authentication is required.",
  "instance": "/api/v1/planner/day"
}
```

### 409 Conflict - plan_stale
```json
{
  "type": "https://taskmind.com/errors/plan_stale",
  "title": "Plan Stale",
  "status": 409,
  "detail": "The plan inputs changed. Reload the day plan.",
  "instance": "/api/v1/planner/assistant"
}
```

### 429 Too Many Requests - rate_limited
```json
{
  "type": "https://taskmind.com/errors/rate_limited",
  "title": "Rate Limited",
  "status": 429,
  "detail": "The AI request rate limit was exceeded.",
  "instance": "/api/v1/planner/assistant"
}
```

**Headers:**
```
Retry-After: 60
```

### 502 Bad Gateway - invalid_ai_response
```json
{
  "type": "https://taskmind.com/errors/invalid_ai_response",
  "title": "Invalid AI Response",
  "status": 502,
  "detail": "The AI response did not match the required schema.",
  "instance": "/api/v1/planner/assistant"
}
```

### 503 Service Unavailable - ai_unavailable
```json
{
  "type": "https://taskmind.com/errors/ai_unavailable",
  "title": "AI Unavailable",
  "status": 503,
  "detail": "The AI provider is not configured or is unavailable.",
  "instance": "/api/v1/planner/assistant"
}
```

### 504 Gateway Timeout - ai_timeout
```json
{
  "type": "https://taskmind.com/errors/ai_timeout",
  "title": "AI Timeout",
  "status": 504,
  "detail": "The AI provider did not respond in time.",
  "instance": "/api/v1/planner/assistant"
}
```

---

## Временные интервалы

Все интервалы возвращаются в **минутах от местной полуночи** в формате `[startMinute, endMinute)`:

| Время   | startMinute | endMinute |
|---------|-------------|-----------|
| 00:00   | 0           | 0         |
| 09:00   | 540         | 540       |
| 09:00-10:00 | 540     | 600       |
| 12:30   | 750         | 750       |
| 18:00   | 1080        | 1080      |
| 23:59   | 1439        | 1439      |

**Пример конвертации:**
```javascript
function minutesToTime(minutes) {
  const hours = Math.floor(minutes / 60);
  const mins = minutes % 60;
  return `${hours.toString().padStart(2, '0')}:${mins.toString().padStart(2, '0')}`;
}

minutesToTime(540);  // "09:00"
minutesToTime(750);  // "12:30"
```

---

## Причины unscheduled

| Код | Описание |
|-----|----------|
| `working_time_over` | Рабочий день закончился |
| `day_full` | День полностью заполнен |
| `no_continuous_window` | Нет непрерывного окна достаточной длины |

---

## Настройка mock-провайдера

По умолчанию используется mock-провайдер, который не делает внешних запросов:

```json
{
  "AI": {
    "Provider": "mock"
  }
}
```

Mock-провайдер:
- ✅ Возвращает валидные JSON-ответы
- ✅ Всегда возвращает `outcome: "analysis"` или `outcome: "no_change"`
- ✅ Не изменяет базовый план
- ✅ Работает без API-ключа
- ✅ Идеально для разработки и тестирования

---

## Настройка Gemini

Для использования реального AI:

```json
{
  "AI": {
    "Provider": "gemini",
    "Gemini": {
      "ApiKey": "your-gemini-api-key",
      "Model": "gemini-4-hydrogen",
      "Temperature": 0.3,
      "MaxOutputTokens": 2048,
      "TimeoutSeconds": 30
    }
  }
}
```

Получить API-ключ: https://ai.google.dev/

---

## Rate Limiting

- **Лимит:** 5 AI-запросов в минуту на пользователя
- **Ответ:** 429 Too Many Requests
- **Header:** `Retry-After: 60` (секунды)
- **Политика:** скользящее окно (sliding window)

**Пример обработки:**
```javascript
async function callAssistant(request) {
  const response = await fetch('/api/v1/planner/assistant', {
    method: 'POST',
    headers: { 'Authorization': `Bearer ${token}` },
    body: JSON.stringify(request)
  });

  if (response.status === 429) {
    const retryAfter = response.headers.get('Retry-After');
    console.log(`Rate limited. Retry after ${retryAfter} seconds.`);
    return null;
  }

  return await response.json();
}
```
