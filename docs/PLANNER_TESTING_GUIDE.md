# TaskMind Planner: Руководство по запуску и тестированию

## 🚀 Быстрый старт

### 1. Требования
- .NET SDK 10.0 или выше
- PostgreSQL 14+ (для продакшена) или SQLite (для тестов)
- (Опционально) Google Gemini API key

### 2. Клонирование и настройка

```bash
git clone https://github.com/FairKill07/TaskMind.git
cd TaskMind
```

### 3. Настройка базы данных

```bash
cd src/TaskMind.API

# Обновить строку подключения в appsettings.json или через user-secrets
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=your_password"

# Применить миграции
dotnet ef database update --project ../TaskMind.Infrastructure
```

### 4. Запуск с mock-провайдером (по умолчанию)

```bash
cd src/TaskMind.API
dotnet run
```

API будет доступен по адресу: **http://localhost:5062**

**Mock-провайдер** включен по умолчанию — никаких внешних API-запросов и затрат.

### 5. (Опционально) Включение Gemini

Отредактируйте `appsettings.json`:

```json
{
  "AI": {
    "Provider": "gemini",
    "Gemini": {
      "ApiKey": "your-gemini-api-key-from-google-ai-studio",
      "Model": "gemini-4-hydrogen",
      "Temperature": 0.3,
      "MaxOutputTokens": 2048,
      "TimeoutSeconds": 30
    }
  }
}
```

Или через user-secrets (рекомендуется):

```bash
dotnet user-secrets set "AI:Provider" "gemini"
dotnet user-secrets set "AI:Gemini:ApiKey" "your-api-key"
```

Получить API-ключ: https://ai.google.dev/

---

## 🧪 Тестирование

### Запуск всех тестов

```bash
dotnet test
```

### Запуск только unit-тестов планировщика

```bash
dotnet test --filter "FullyQualifiedName~DayPlannerTests"
```

### Запуск интеграционных тестов ассистента

```bash
dotnet test --filter "FullyQualifiedName~PlannerAssistantIntegrationTests"
```

### Тесты с детальным выводом

```bash
dotnet test --verbosity normal
```

---

## 📊 Покрытие тестами

### Этап A: Базовый планировщик (12 unit-тестов)
- ✅ `Compute_EmptyDay_ReturnsEmptyPlan`
- ✅ `Compute_SingleTask_SchedulesTask`
- ✅ `Compute_TaskWithDefaultEstimate_MarksAsDefaultEstimate`
- ✅ `Compute_OverdueTasks_ScheduledFirst`
- ✅ `Compute_BreakAfter90Minutes_InsertsBreak`
- ✅ `Compute_EventOverlapsWorkingHours_BlocksTime`
- ✅ `Compute_AllDayEvent_DoesNotBlockTime`
- ✅ `Compute_DoneTask_NotScheduled`
- ✅ `Compute_ReviewTask_Scheduled`
- ✅ `Compute_TaskDoesNotFit_Unscheduled`
- ✅ `Compute_StartAfterCurrentTime_RoundsUp`
- ✅ `Compute_LoadPercent_Calculated`

### Этап B: AI-ассистент analyze (7 интеграционных тестов)
- ✅ `Analyze_WithTasks_ReturnsAnalysis`
- ✅ `Suggest_WithoutChanges_ReturnsNoChange`
- ✅ `Assistant_WithStaleVersion_ReturnsPlanStaleError`
- ✅ `Assistant_WithInvalidMode_ReturnsInvalidRequest`
- ✅ `Assistant_WithLongInstruction_ReturnsInvalidRequest`
- ✅ `Assistant_PreviewMode_DoesNotModifyData`
- ✅ `GetDayPlan_WithoutAiKey_StillWorks`

**Итого: 19 тестов** ✅

---

## 🌐 Тестирование через HTTP

### Использование файлов .http

Откройте `src/TaskMind.API/TaskMind.Planner.http` в VS Code или Rider.

**Шаг 1: Получить токен**
```http
POST http://localhost:5062/api/v1/auth/login
Content-Type: application/json

{
  "email": "test@example.com",
  "password": "Test123!",
  "rememberMe": false
}
```

**Шаг 2: Получить план дня**
```http
GET http://localhost:5062/api/v1/planner/day?date=2026-12-02&timeZone=Europe/Kyiv
Authorization: Bearer YOUR_TOKEN_HERE
```

**Шаг 3: Запросить анализ AI**
```http
POST http://localhost:5062/api/v1/planner/assistant
Authorization: Bearer YOUR_TOKEN_HERE
Content-Type: application/json

{
  "date": "2026-12-02",
  "timeZone": "Europe/Kyiv",
  "planVersion": "PLAN_VERSION_FROM_STEP_2",
  "mode": "analyze",
  "locale": "en"
}
```

---

## 🔍 Верификация работы mock-провайдера

### Проверка, что mock-провайдер активен

```bash
# Запустить API
dotnet run --project src/TaskMind.API

# В другом терминале
curl -X POST http://localhost:5062/api/v1/planner/assistant \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "date": "2026-12-02",
    "timeZone": "Europe/Kyiv",
    "planVersion": "test",
    "mode": "analyze"
  }'
```

**Ожидаемый результат:**
- Статус: 200 OK (если токен валидный) или 401 (если нет токена)
- Ответ содержит `"outcome": "analysis"`
- Insights содержат: `"This is a mock response"`
- Нет внешних HTTP-запросов к Google API

### Проверка логов

Mock-провайдер не логирует промпты и не делает внешних запросов:

```bash
# В логах НЕ должно быть:
# - "generativelanguage.googleapis.com"
# - "Gemini HTTP request"
# - API keys

# В логах ДОЛЖНО быть:
# - "Planner assistant completed"
# - "Provider=mock"
# - "Outcome=analysis" или "Outcome=no_change"
```

---

## 🐛 Отладка

### Проблема: AI-ассистент возвращает 503 ai_unavailable

**Причина:** Провайдер "gemini" выбран, но API-ключ не настроен.

**Решение:**
```json
{
  "AI": {
    "Provider": "mock"  // Вернуться к mock-провайдеру
  }
}
```

### Проблема: 429 rate_limited

**Причина:** Превышен лимит 5 запросов в минуту.

**Решение:** Подождать 60 секунд или использовать значение из header `Retry-After`.

### Проблема: 409 plan_stale

**Причина:** Задачи/события изменились между получением плана и запросом к ассистенту.

**Решение:** 
1. Снова вызвать `GET /api/v1/planner/day`
2. Получить новый `planVersion`
3. Повторить запрос к ассистенту с новой версией

### Проблема: Тесты падают с ошибкой БД

**Причина:** Возможно, SQLite не установлен или конфликт пакетов.

**Решение:**
```bash
# Переустановить пакеты тестов
dotnet restore tests/TaskMind.Tests

# Очистить и пересобрать
dotnet clean
dotnet build
```

---

## 📝 Примеры использования

### Сценарий 1: Получить план на сегодня

```bash
curl -X GET "http://localhost:5062/api/v1/planner/day?timeZone=Europe/Kyiv" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### Сценарий 2: Узнать, почему задача не поместилась

```bash
# 1. Получить план
PLAN=$(curl -X GET "http://localhost:5062/api/v1/planner/day?date=2026-12-02&timeZone=Europe/Kyiv" \
  -H "Authorization: Bearer YOUR_TOKEN")

# 2. Извлечь planVersion
PLAN_VERSION=$(echo $PLAN | jq -r '.planVersion')

# 3. Попросить AI объяснить
curl -X POST "http://localhost:5062/api/v1/planner/assistant" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"date\": \"2026-12-02\",
    \"timeZone\": \"Europe/Kyiv\",
    \"planVersion\": \"$PLAN_VERSION\",
    \"mode\": \"analyze\"
  }"
```

### Сценарий 3: Попросить AI освободить время

```bash
curl -X POST "http://localhost:5062/api/v1/planner/assistant" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "date": "2026-12-02",
    "timeZone": "Europe/Kyiv",
    "planVersion": "VERSION",
    "mode": "suggest",
    "instruction": "Keep the afternoon free for an important meeting"
  }'
```

---

## 📚 Дополнительная документация

- **Примеры ответов:** `docs/PLANNER_API_EXAMPLES.md`
- **HTTP-запросы:** `src/TaskMind.API/TaskMind.Planner.http`
- **Технические детали:** `README.md`
- **ТЗ:** `D:\Загрузки\Telegram Desktop\TaskMind-Planner-Backend-TZ.txt`

---

## ✅ Чек-лист готовности

Перед тем как считать реализацию завершенной, убедитесь:

- [x] `dotnet build` проходит без ошибок
- [x] `dotnet test` — все тесты зеленые (19/19)
- [x] GET `/api/v1/planner/day` возвращает валидный план
- [x] POST `/api/v1/planner/assistant` (analyze) работает с mock-провайдером
- [x] POST `/api/v1/planner/assistant` (suggest) работает с mock-провайдером
- [x] Rate limiting работает (5 запросов/мин)
- [x] ProblemDetails возвращается для всех ошибок
- [x] 409 plan_stale работает при изменении данных
- [x] Preview mode не изменяет задачи/события
- [x] Swagger UI доступен на `/swagger`
- [x] Документация и примеры созданы

---

## 🎯 Следующие шаги (опционально)

### Расширенное тестирование с Gemini

1. Получить API-ключ: https://ai.google.dev/
2. Настроить провайдер: `"AI:Provider": "gemini"`
3. Добавить ключ: `"AI:Gemini:ApiKey": "your-key"`
4. Перезапустить API
5. Протестировать реальные AI-ответы

### Production deployment

1. Настроить переменные окружения
2. Включить HTTPS
3. Настроить CORS для фронтенда
4. Настроить PostgreSQL
5. Добавить мониторинг и логирование
6. Настроить backup БД

---

**Версия документа:** 1.0  
**Дата:** 2026-11-28  
**Статус:** ✅ Stage A+B+C Complete
