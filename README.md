# TaskMind API

🚀 RESTful API для управления задачами, календарем и персональной продуктивностью с интеллектуальным планировщиком дня.

## Новое в последней версии ✨

### **Планировщик дня и AI-ассистент (v1.0)**

Реализован серверный планировщик, который автоматически строит выполнимое расписание на день с учетом рабочих часов, встреч, приоритетов и времени на отдых.

#### Основные возможности:

- **GET /api/v1/planner/day** — базовый план дня
  - Автоматическое размещение задач в рабочее окно
  - Учет фиксированных встреч и all-day событий
  - Перерывы 10 минут после 90 минут работы
  - Группировка: просроченные → на дату → будущие
  - Сортировка: приоритет → дедлайн → статус InProgress
  - Метрики нагрузки и свободного времени
  - Детерминированный `planVersion` для отслеживания изменений

- **POST /api/v1/planner/assistant** — AI-ассистент
  - **analyze** — объясняет нагрузку, конфликты, причины неразмещенных задач
  - **suggest** — предлагает альтернативу с учетом пожеланий пользователя
  - Поддержка Gemini и mock-провайдера для разработки
  - Rate limiting: 5 запросов в минуту на пользователя
  - Объединение одинаковых параллельных запросов
  - ProblemDetails с кодами: `plan_stale`, `rate_limited`, `ai_unavailable`, `ai_timeout`

#### Технические детали:

- Режим **preview**: запросы не изменяют задачи, дедлайны, оценки и статусы
- Часовые пояса: IANA-идентификаторы (например, `Europe/Kyiv`)
- Интервалы в минутах от местной полуночи `[start, end)`
- Чистый `DayPlanner` с передаваемыми временем и правилами
- Read-only `PlannerRepository` с минимальными проекциями
- Серверная валидация AI-ответов и пересчет метрик
- Логирование без промптов и пользовательских данных

#### Конфигурация AI-провайдера:

```json
{
  "AI": {
    "Provider": "mock",  // "mock" или "gemini"
    "Gemini": {
      "ApiKey": "",
      "Model": "gemini-1.5-flash",
      "Temperature": 0.3,
      "MaxOutputTokens": 2048,
      "TimeoutSeconds": 30
    }
  }
}
```

По умолчанию используется **mock-провайдер**, который возвращает валидные ответы без обращения к внешним API и без затрат.

#### Тесты:

- ✅ 12 unit-тестов для `DayPlanner` (xUnit + SQLite in-memory)
- ✅ Покрытие: пустой день, перерывы, встречи, all-day, просроченные, Review/Done, loadPercent
- ✅ Интеграционные тесты: `analyze`/`suggest`, `plan_stale`, rate limiting (готовятся)

---

## 📋 Основные возможности

- ✅ **Аутентификация и авторизация**: JWT + Refresh tokens
- ✅ **Управление задачами**: CRUD, статусы (Todo/InProgress/Review/Done), приоритеты, дедлайны, оценки времени
- ✅ **Подзадачи и теги**: вложенные задачи, тегирование
- ✅ **Категории**: цветовое кодирование
- ✅ **Календарь событий**: встречи, all-day события, временные интервалы
- ✅ **Dashboard**: метрики продуктивности, предстоящие события, задачи на сегодня
- ✅ **Планировщик дня**: автоматическое построение расписания с AI-ассистентом
- ✅ **Email-уведомления**: верификация, сброс пароля (Mailtrap)
- ✅ **Настройки внешнего вида**: темы и цветовые акценты

## 🛠️ Технологический стек

- **.NET 10** — последняя версия платформы
- **PostgreSQL** — основная БД
- **Entity Framework Core 10** — ORM
- **MediatR** — CQRS pattern
- **FluentValidation** — валидация запросов
- **JWT** — аутентификация
- **BCrypt.Net** — хеширование паролей
- **MailKit** — email-уведомления
- **Swashbuckle** — Swagger/OpenAPI документация
- **xUnit + FluentAssertions** — тестирование
- **Google Gemini API** — AI-ассистент планировщика

## 🏗️ Архитектура

Проект построен на **Clean Architecture** с разделением на слои:

```
src/
├── TaskMind.Domain/          # Бизнес-логика и сущности
├── TaskMind.Application/     # Use cases, CQRS, валидация
│   ├── Features/
│   │   ├── Tasks/           # Задачи
│   │   ├── Events/          # События
│   │   ├── Planner/         # Планировщик дня
│   │   │   ├── Models/      # Доменные модели планировщика
│   │   │   ├── DTOs/        # API-контракты
│   │   │   ├── Services/    # DayPlanner, IntervalMath, PlanMapper
│   │   │   ├── Assistant/   # AI-оркестрация, валидация
│   │   │   ├── Abstractions/ # Интерфейсы
│   │   │   ├── Commands/    # RunAssistant
│   │   │   └── Queries/     # GetDayPlan
│   │   ├── Dashboard/       # Дашборд
│   │   └── Auth/            # Аутентификация
├── TaskMind.Infrastructure/  # БД, репозитории, внешние сервисы
│   ├── AI/                  # Gemini и Mock AI-клиенты
│   ├── Repositories/        # Доступ к данным
│   └── Services/            # Email, JWT, rate limiting
└── TaskMind.API/            # REST API endpoints, controllers

tests/
└── TaskMind.Tests/          # Unit и интеграционные тесты
```

## 🚀 Быстрый старт

### Требования

- .NET SDK 10.0 или выше
- PostgreSQL 14+
- (Опционально) Mailtrap аккаунт для email
- (Опционально) Google Gemini API key для AI-ассистента

### 1. Клонирование и настройка

```bash
git clone https://github.com/FairKill07/TaskMind.git
cd TaskMind
```

### 2. Настройка БД

Обновите строку подключения в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "User ID=postgres;Password=postgres;Host=localhost;Port=5432;Database=task_mind"
  }
}
```

### 3. Применение миграций

```bash
cd src/TaskMind.API
dotnet ef database update
```

### 4. Запуск

```bash
dotnet run --project src/TaskMind.API
```

API будет доступен по адресу: **http://localhost:5062**

Swagger UI: **http://localhost:5062/swagger**

### 5. (Опционально) Настройка AI-провайдера

Для использования Gemini вместо mock-провайдера:

```json
{
  "AI": {
    "Provider": "gemini",
    "Gemini": {
      "ApiKey": "your-gemini-api-key"
    }
  }
}
```

**По умолчанию используется mock-провайдер** — платные запросы не выполняются.

## 🧪 Тестирование

```bash
# Запуск всех тестов
dotnet test

# Запуск только unit-тестов планировщика
dotnet test --filter "FullyQualifiedName~DayPlannerTests"

# С детальным выводом
dotnet test --verbosity normal
```

## 📡 API Endpoints

### Планировщик дня

```http
# Получить план дня
GET /api/v1/planner/day?date=2026-12-02&timeZone=Europe/Kyiv
Authorization: Bearer {token}

# Запросить анализ или предложение AI-ассистента
POST /api/v1/planner/assistant
Authorization: Bearer {token}
Content-Type: application/json

{
  "date": "2026-12-02",
  "timeZone": "Europe/Kyiv",
  "planVersion": "abc123...",
  "mode": "analyze",  // или "suggest"
  "instruction": "Keep the afternoon free for code review.",
  "locale": "en"
}
```

### Аутентификация

```http
# Регистрация
POST /api/v1/auth/register

# Вход
POST /api/v1/auth/login

# Обновление токена
POST /api/v1/auth/refresh-token
```

### Задачи

```http
# Получить все задачи
GET /api/v1/tasks?status=Todo&priority=High

# Создать задачу
POST /api/v1/tasks

# Обновить задачу
PATCH /api/v1/tasks/{id}

# Удалить задачу
DELETE /api/v1/tasks/{id}
```

### События

```http
# Получить события
GET /api/v1/events?startDate=2026-11-01&endDate=2026-11-30

# Создать событие
POST /api/v1/events
```

### Dashboard

```http
# Получить сводку
GET /api/v1/dashboard/summary
```

Полная документация доступна в **Swagger UI** после запуска приложения.

## 🔧 Конфигурация

Основные настройки в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "..."
  },
  "Jwt": {
    "SecretKey": "your-secret-key-min-32-characters",
    "AccessTokenExpirationMinutes": "15"
  },
  "RefreshToken": {
    "ExpirationDays": "7",
    "RememberMeExpirationDays": "30"
  },
  "Email": {
    "UseSandbox": "true",
    "FromEmail": "noreply@taskmind.com"
  },
  "AI": {
    "Provider": "mock",
    "Gemini": {
      "ApiKey": "",
      "Model": "gemini-1.5-flash"
    }
  }
}
```

## 🐳 Docker

```bash
# Сборка образа
docker build -t taskmind-api .

# Запуск с docker-compose
docker-compose up -d
```

## 📝 Changelog

### v1.1.0 (2026-11-28) — **Планировщик дня и AI-ассистент**

#### Добавлено:
- ✨ **GET /api/v1/planner/day** — автоматическое построение расписания дня
- ✨ **POST /api/v1/planner/assistant** — AI-анализ и предложения (analyze/suggest)
- ✨ Чистый `DayPlanner` с детерминированным алгоритмом размещения задач
- ✨ Поддержка Google Gemini и mock-провайдера для разработки
- ✨ `PlanValidator` — валидация AI-ответов на стороне сервера
- ✨ `PlanDiff` — автоматическое вычисление изменений между планами
- ✨ Rate limiting: 5 AI-запросов в минуту на пользователя
- ✨ Объединение идентичных параллельных AI-запросов
- ✨ ProblemDetails с кодами: `plan_stale`, `rate_limited`, `ai_unavailable`
- ✨ `planVersion` — детерминированный SHA-256 для отслеживания изменений
- ✨ Интервальная арифметика: `IntervalMath` для работы с временными окнами
- ✨ `TimeZoneResolver` с кешем для IANA timezone
- ✨ 12 unit-тестов для `DayPlanner` (xUnit + SQLite in-memory)
- ✨ Логирование AI-запросов без промптов и пользовательских данных

#### Алгоритм планирования:
- ⚙️ Рабочее окно из профиля, старт не раньше текущего времени
- ⚙️ Фиксированные встречи, all-day события отдельно
- ⚙️ Группировка задач: просроченные → на дату → будущие/без даты
- ⚙️ Сортировка: приоритет → дедлайн → InProgress → ID
- ⚙️ Перерыв 10 мин после 90 мин работы
- ⚙️ Естественная пауза заменяет отдельный перерыв
- ⚙️ Метрики: `loadPercent`, `capacityMinutes`, `freeMinutes`

#### Режим preview:
- 🔒 Запросы планировщика не создают события
- 🔒 Не изменяют задачи, дедлайны, оценки и статусы
- 🔒 Безопасное тестирование без побочных эффектов

### v1.0.0 (2024) — Первый релиз
- 🎉 Базовая функциональность: задачи, события, категории
- 🎉 JWT-аутентификация
- 🎉 Dashboard с метриками
- 🎉 Email-уведомления

## 📄 Лицензия

MIT License

## 👥 Автор

**FairKill07**

GitHub: [github.com/FairKill07](https://github.com/FairKill07)

---

⭐ Если проект был полезен, поставьте звезду на GitHub!
