# TaskMind API

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14%2B-4169E1?logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green)

**TaskMind** — REST API для управления задачами, календарём и личной продуктивностью. Сервис помогает вести задачи и встречи, видеть нагрузку на день, получать аналитику и автоматически строить расписание с AI-ассистентом.

Проект построен на **.NET 10** по принципам **Clean Architecture**: доменная модель отделена от приложения, инфраструктуры и HTTP-слоя. Внутри используется **CQRS (MediatR)**, **EF Core + PostgreSQL**, **JWT-аутентификация** и **FluentValidation**.

---

## Содержание

- [Возможности](#возможности)
- [Технологии](#технологии)
- [Архитектура](#архитектура)
- [Быстрый старт](#быстрый-старт)
- [Конфигурация](#конфигурация)
- [API](#api)
- [Примеры запросов](#примеры-запросов)
- [Тестирование](#тестирование)
- [Docker](#docker)
- [Документация](#документация)
- [Безопасность](#безопасность)
- [Лицензия](#лицензия)

---

## Возможности

### Задачи и подзадачи

- Полный CRUD задач: создание, чтение, обновление, удаление.
- Статусы: `Todo`, `InProgress`, `Review`, `Done`.
- Приоритеты: `Low`, `Medium`, `High`.
- Дедлайны, описание, оценка времени в минутах.
- Подзадачи с отметкой выполнения и расчётом прогресса.
- Теги и категории с цветовым кодированием.
- Фильтрация по статусу, приоритету, категории, тегу и просрочке.
- Поиск по заголовку и описанию, сортировка по дедлайну, приоритету, названию и дате создания.

### Календарь

- События на день или диапазон дат.
- Поддержка событий на весь день и событий с временным интервалом.
- Цвет события, интеграция с нагрузкой дня и планировщиком.

### Планировщик дня

- `GET /api/v1/planner/day` — автоматическое расписание на выбранную дату.
- Учёт рабочих часов из профиля пользователя.
- Фиксированные встречи и all-day события.
- Приоритеты, дедлайны и статус `InProgress` при сортировке.
- Перерывы после длительных блоков работы.
- Метрики: `capacityMinutes`, `freeMinutes`, `scheduledTaskCount`, `loadPercent`.
- Детерминированный `planVersion` для отслеживания изменений плана.
- Режим предпросмотра: `POST /api/v1/planner/scheduling/preview` не изменяет данные, а `apply` применяет выбранный план.

### AI-ассистент

- `POST /api/v1/planner/assistant` с режимами `analyze` и `suggest`.
- Анализ нагрузки, конфликтов и причин, по которым задачи не поместились в день.
- Предложение альтернативного расписания с серверной валидацией ответа AI.
- История диалогов и карточки действий: threads, messages, apply/dismiss.
- Разбиение крупной задачи на подзадачи.
- Провайдеры `mock` (по умолчанию, без внешних вызовов) и `gemini`.
- Ограничение частоты AI-запросов и объединение одинаковых параллельных запросов.
- Ошибки в формате `ProblemDetails`: `plan_stale`, `rate_limited`, `ai_unavailable`, `ai_timeout`.

### Дашборд и аналитика

- Сводка дня: задачи, дедлайны, загрузка, ближайшие события.
- Аналитика за период `day`, `week`, `month`, `year`.
- График завершённых задач, дневная нагрузка и разбивка по категориям.

### Пользователи и безопасность

- Регистрация с подтверждением email.
- JWT access-токены и refresh-токены с ротацией.
- Восстановление пароля, повторная отправка письма, выход с отзывом токена.
- Профиль, рабочие часы, смена пароля, удаление аккаунта.
- Настройки внешнего вида: тема и акцентный цвет.
- Хеширование паролей BCrypt, защита от перебора email при восстановлении пароля.

### Инфраструктура

- Swagger UI с Bearer-авторизацией.
- Health checks: приложение и подключение к базе данных.
- Централизованная обработка ошибок и `ProblemDetails`.
- Dockerfile и Docker Compose.
- Unit- и интеграционные тесты на xUnit, FluentAssertions и SQLite in-memory.

---

## Технологии

| Слой | Технологии |
| --- | --- |
| Платформа | .NET 10, ASP.NET Core |
| Данные | PostgreSQL, EF Core 10, Npgsql |
| Архитектура | Clean Architecture, CQRS, MediatR, Repository + Unit of Work |
| Валидация | FluentValidation |
| Аутентификация | JWT Bearer, refresh-токены, BCrypt.Net |
| Email | MailKit, Mailtrap (sandbox / production) |
| AI | Google Gemini API, mock-провайдер |
| Документация | Swashbuckle / OpenAPI |
| Тесты | xUnit, FluentAssertions, EF Core SQLite in-memory |
| Контейнеризация | Docker, Docker Compose |

---

## Архитектура

```
┌──────────────────────────────────────────────┐
│                TaskMind.API                  │
│  Controllers · JWT · Swagger · Middleware    │
└──────────────────────┬───────────────────────┘
                       │
┌──────────────────────▼───────────────────────┐
│            TaskMind.Application              │
│  CQRS · Validators · Planner · AI orchestration │
└──────────────────────┬───────────────────────┘
                       │
┌──────────────────────▼───────────────────────┐
│               TaskMind.Domain                │
│  Entities · Value Objects · Enums            │
└──────────────────────▲───────────────────────┘
                       │
┌──────────────────────┴───────────────────────┐
│           TaskMind.Infrastructure            │
│  EF Core · Repositories · Email · JWT · AI   │
└──────────────────────────────────────────────┘
```

Зависимости направлены внутрь: `API → Application → Domain`, а `Infrastructure` реализует интерфейсы приложения. Доменный слой не зависит от EF Core, ASP.NET Core и внешних сервисов.

```
src/
├── TaskMind.API/             # HTTP API, контроллеры, Startup, Swagger
├── TaskMind.Application/     # Use cases, CQRS, DTO, валидация, планировщик
├── TaskMind.Domain/          # Сущности, value objects, enum'ы
└── TaskMind.Infrastructure/  # EF Core, репозитории, миграции, email, AI
tests/
└── TaskMind.Tests/           # Unit- и интеграционные тесты
docs/                         # Подробные руководства
```

---

## Быстрый старт

### Требования

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) или новее.
- PostgreSQL 14+.
- Опционально: Docker и Docker Compose.
- Опционально: аккаунт [Mailtrap](https://mailtrap.io/) для писем.
- Опционально: ключ Google Gemini для AI-ассистента.

### 1. Клонирование

```bash
git clone https://github.com/FairKill07/TaskMind.git
cd TaskMind
```

### 2. Настройка подключения и секретов

Для локальной разработки рекомендуются **User Secrets** — они не попадают в Git:

```bash
cd src/TaskMind.API

dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres"
dotnet user-secrets set "Jwt:SecretKey" "<случайная-строка-минимум-32-символа>"
dotnet user-secrets set "Email:Sandbox:Username" "your_mailtrap_username"
dotnet user-secrets set "Email:Sandbox:Password" "your_mailtrap_password"
```

Альтернативы:

- отредактировать `src/TaskMind.API/appsettings.Development.json`;
- задать переменные окружения в формате .NET: `ConnectionStrings__DefaultConnection`, `Jwt__SecretKey`, `Email__Sandbox__Username` и т. д.;
- использовать `.env` только для Docker Compose (см. раздел [Docker](#docker)). Команда `dotnet run` **не загружает `.env` автоматически**.

> `Jwt:SecretKey` должен быть не короче 32 символов. В репозитории лежит только placeholder — замените его перед запуском.

### 3. База данных и миграции

Создайте базу данных:

```bash
createdb -U postgres task_mind
```

или через `psql`:

```sql
CREATE DATABASE task_mind;
```

Установите EF Core CLI и примените миграции:

```bash
dotnet tool install --global dotnet-ef --version 10.*

dotnet ef database update \
  --project src/TaskMind.Infrastructure \
  --startup-project src/TaskMind.API
```

### 4. Запуск

```bash
dotnet run --project src/TaskMind.API
```

Приложение будет доступно по адресам:

| Ресурс | URL |
| --- | --- |
| API | http://localhost:5062 |
| Swagger UI | http://localhost:5062/swagger |
| Health check | http://localhost:5062/health |
| Health + БД | http://localhost:5062/api/v1/health/db |

### 5. Проверка

```bash
curl http://localhost:5062/health
```

Ожидаемый ответ:

```json
{
  "status": "healthy",
  "timestamp": "2026-11-29T10:00:00Z",
  "version": "1.0.0",
  "environment": "Development"
}
```

---

## Конфигурация

Основные настройки находятся в `src/TaskMind.API/appsettings.json` и переопределяются файлами окружения, User Secrets или переменными окружения.

| Ключ | Назначение | По умолчанию |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | Строка подключения к PostgreSQL | `localhost`, база `task_mind` |
| `Jwt:SecretKey` | Секрет для подписи JWT (минимум 32 символа) | placeholder |
| `Jwt:Issuer` / `Jwt:Audience` | Издатель и получатель токена | `TaskMind` |
| `Jwt:AccessTokenExpirationMinutes` | Время жизни access-токена | `15` |
| `RefreshToken:ExpirationDays` | Время жизни refresh-токена | `7` |
| `RefreshToken:RememberMeExpirationDays` | Refresh-токен при «запомнить меня» | `30` |
| `Email:UseSandbox` | Использовать sandbox Mailtrap | `true` |
| `Email:Sandbox:*` | SMTP-доступ sandbox | placeholder |
| `Email:Production:*` | SMTP-доступ production | placeholder |
| `App:FrontendUrl` / `App:BackendUrl` | URL для ссылок в письмах | `localhost` |
| `Cors:AllowedOrigins` | Разрешённые origins | `localhost:3000`, `5173`, `5174` |
| `TokenExpiration:EmailVerificationHours` | Срок жизни токена подтверждения email | `24` |
| `TokenExpiration:PasswordResetHours` | Срок жизни токена сброса пароля | `1` |
| `UseHttpsRedirection` | Редирект на HTTPS | `true` |
| `AI:Provider` | `mock` или `gemini` | `mock` |
| `AI:Gemini:ApiKey` | Ключ Google Gemini | пусто |
| `AI:Gemini:Model` | Модель Gemini | `gemini-4-hydrogen` |
| `AI:Gemini:Temperature` | Температура генерации | `0.3` |
| `AI:Gemini:MaxOutputTokens` | Максимум токенов ответа | `2048` |
| `AI:Gemini:TimeoutSeconds` | Таймаут запроса к AI | `30` |

Переменные окружения используют двойное подчёркивание для вложенности:

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres"
export Jwt__SecretKey="your-strong-secret"
export AI__Provider="mock"
```

### AI-провайдер

По умолчанию используется `mock`: он возвращает валидные ответы без внешних запросов и затрат. Для Gemini:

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

Ключ можно получить в [Google AI Studio](https://aistudio.google.com/). Не храните его в Git.

---

## API

Базовый URL: `http://localhost:5062/api/v1`.

Защищённые эндпоинты требуют заголовок:

```http
Authorization: Bearer <access_token>
```

Полная интерактивная документация — в **Swagger UI**: `http://localhost:5062/swagger`.

### Аутентификация

| Метод | Путь | Описание |
| --- | --- | --- |
| `POST` | `/auth/register` | Регистрация |
| `POST` | `/auth/login` | Вход, выдача access/refresh токенов |
| `POST` | `/auth/refresh` | Обновление access-токена |
| `POST` | `/auth/logout` | Выход и отзыв refresh-токена |
| `POST` | `/auth/verify-email` | Подтверждение email по токену |
| `GET` | `/auth/verify-email?token=...` | Подтверждение email по ссылке из письма |
| `POST` | `/auth/resend-verification` | Повторная отправка письма |
| `POST` | `/auth/forgot-password` | Запрос сброса пароля |
| `POST` | `/auth/reset-password` | Установка нового пароля |
| `GET` | `/auth/reset-password?token=...` | Страница сброса пароля |

### Пользователь

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/user/profile` | Профиль и рабочие часы |
| `PATCH` | `/user/profile` | Обновление профиля |
| `POST` | `/user/change-password` | Смена пароля |
| `DELETE` | `/user/account` | Удаление аккаунта |
| `GET` | `/user/appearance` | Тема и акцентный цвет |
| `PATCH` | `/user/appearance` | Обновление внешнего вида |

### Задачи

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/tasks` | Список задач с фильтрами и сортировкой |
| `GET` | `/tasks/{id}` | Задача по ID |
| `POST` | `/tasks` | Создание задачи |
| `PATCH` | `/tasks/{id}` | Обновление задачи |
| `DELETE` | `/tasks/{id}` | Удаление задачи |
| `POST` | `/tasks/{id}/subtasks` | Добавление подзадачи |
| `PATCH` | `/tasks/subtasks/{id}` | Обновление подзадачи |
| `DELETE` | `/tasks/subtasks/{id}` | Удаление подзадачи |

Параметры `GET /tasks`: `status`, `priority`, `categoryId`, `tag`, `isOverdue`, `search`, `sortBy`, `now`.

### События, категории и теги

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/events?startDate=YYYY-MM-DD&endDate=YYYY-MM-DD` | События за период |
| `POST` | `/events` | Создание события |
| `PATCH` | `/events/{id}` | Обновление события |
| `DELETE` | `/events/{id}` | Удаление события |
| `GET` | `/categories` | Список категорий |
| `GET` | `/tags?search=...` | Поиск тегов для автодополнения |

### Дашборд и аналитика

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/dashboard/summary` | Сводка дня |
| `GET` | `/analytics/summary?period=week` | Общая аналитика за период |
| `GET` | `/analytics/completion-chart?period=month` | График завершённых задач |
| `GET` | `/analytics/daily-load?period=week` | Нагрузка по дням |
| `GET` | `/analytics/by-category?period=month` | Разбивка по категориям |

Период: `day`, `week`, `month`, `year`.

### Планировщик

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/planner/day?date=YYYY-MM-DD&timeZone=Europe/Kyiv` | План дня |
| `POST` | `/planner/assistant` | Анализ или предложение AI |
| `POST` | `/planner/scheduling/preview` | Предпросмотр расписания без изменений |
| `POST` | `/planner/scheduling/apply` | Применение расписания |

`date` и `timeZone` опциональны: по умолчанию берётся сегодняшняя дата и часовой пояс пользователя/сервера. Для `timeZone` используйте IANA-идентификаторы, например `Europe/Kyiv`.

### AI-ассистент

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/assistant/threads` | Список диалогов |
| `POST` | `/assistant/threads` | Создать диалог |
| `DELETE` | `/assistant/threads/{id}` | Удалить диалог |
| `GET` | `/assistant/messages?limit=30&before=...` | История сообщений |
| `POST` | `/assistant/messages` | Отправить сообщение |
| `POST` | `/assistant/actions/apply` | Применить выбранные карточки |
| `POST` | `/assistant/actions/{id}/dismiss` | Отклонить карточку |
| `POST` | `/assistant/task-preview` | Предпросмотр задачи |

### Служебные

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/health` | Health check приложения (ASP.NET Core) |
| `GET` | `/api/v1/health` | Health check с версией и окружением |
| `GET` | `/api/v1/health/db` | Проверка подключения к PostgreSQL |
| `GET` | `/swagger` | Swagger UI |

> `POST /api/v1/ai/task-breakdown` — экспериментальный эндпоинт разбиения задачи на подзадачи. Для него нужен отдельный ключ `AI:ApiKey` (OpenAI-совместимый), поэтому по умолчанию он возвращает `503`.

---

## Примеры запросов

### Регистрация

```bash
curl -X POST http://localhost:5062/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "fullName": "Ada Lovelace",
    "email": "ada@example.com",
    "password": "StrongPass123!",
    "passwordConfirmation": "StrongPass123!",
    "termsAccepted": true
  }'
```

### Вход

```bash
curl -X POST http://localhost:5062/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "ada@example.com",
    "password": "StrongPass123!",
    "rememberMe": true
  }'
```

В ответ придут `accessToken` и `refreshToken`. Сохраните access-токен:

```bash
export TOKEN="<accessToken>"
```

### Создание задачи

```bash
curl -X POST http://localhost:5062/api/v1/tasks \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Подготовить релиз",
    "description": "Собрать changelog и проверить миграции",
    "priority": 2,
    "dueAt": "2026-12-02T18:00:00Z",
    "estimatedTimeMinutes": 90,
    "tags": ["release", "backend"]
  }'
```

В JSON-enum'ах `Priority` передаётся числом: `0` — `Low`, `1` — `Medium`, `2` — `High`. В query-параметрах можно использовать имена: `?priority=High`.

### План дня

```bash
curl "http://localhost:5062/api/v1/planner/day?date=2026-12-02&timeZone=Europe/Kyiv" \
  -H "Authorization: Bearer $TOKEN"
```

### AI-ассистент

```bash
curl -X POST http://localhost:5062/api/v1/planner/assistant \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "date": "2026-12-02",
    "timeZone": "Europe/Kyiv",
    "planVersion": "<planVersion из GET /planner/day>",
    "mode": "analyze",
    "instruction": "Оставь время после обеда для код-ревью",
    "locale": "ru"
  }'
```

Режим `analyze` объясняет текущий план, `suggest` предлагает изменения. AI-запросы ограничены пятью запросами в минуту на пользователя.

---

## Тестирование

```bash
# Все тесты
dotnet test

# Только тесты планировщика
dotnet test --filter "FullyQualifiedName~DayPlannerTests"

# С подробным выводом
dotnet test --verbosity normal
```

Тесты используют SQLite in-memory, поэтому PostgreSQL для их запуска не нужен.

---

## Docker

Docker Compose запускает только API. PostgreSQL должна быть доступна по адресу из `DATABASE_URL` (локально или во внешней сети).

### 1. Подготовка окружения

```bash
cp .env.example .env
```

Заполните в `.env` как минимум:

```env
DATABASE_URL=User ID=postgres;Password=your_password;Host=host.docker.internal;Port=5432;Database=task_mind
JWT_SECRET_KEY=<случайная-строка-минимум-32-символа>
```

Для подключения к PostgreSQL на хосте из контейнера используйте `host.docker.internal` (Docker Desktop) или IP хоста в Linux.

### 2. Запуск

```bash
docker compose up --build -d
```

Проверка:

```bash
docker compose ps
docker compose logs -f api
curl http://localhost:5062/health
```

Остановка:

```bash
docker compose down
```

### 3. Ручная сборка

```bash
docker build -t taskmind-api .
docker run --rm -p 5062:5062 --env-file .env taskmind-api
```

---

## Документация

- [Локальная разработка](docs/LOCAL_DEVELOPMENT.md)
- [Настройка окружения и секретов](docs/ENVIRONMENT_SETUP.md)
- [Docker-развёртывание](docs/DOCKER_DEPLOYMENT.md)
- [Настройка email (Mailtrap)](docs/EMAIL_SETUP.md)
- [Настройка AI (Gemini)](docs/AI_CONFIGURATION.md)
- [Примеры Planner API](docs/PLANNER_API_EXAMPLES.md)
- [Тестирование планировщика](docs/PLANNER_TESTING_GUIDE.md)
- [AI-ассистент: чат и действия](docs/ASSISTANT_CHAT.md)
- [История изменений](CHANGELOG.md)

---

## Безопасность

- Не коммитьте `.env`, `appsettings.*.local.json`, User Secrets и реальные ключи.
- `Jwt:SecretKey` должен быть случайным и содержать минимум 32 символа.
- Для production используйте HTTPS через reverse proxy и отключите `UseHttpsRedirection` только если proxy уже выполняет редирект.
- Ограничьте `Cors:AllowedOrigins` конкретными доменами.
- Регулярно ротируйте SMTP- и AI-ключи.
- Если реальные credentials когда-либо попадали в публичный репозиторий, считайте их скомпрометированными и замените.

---

## Лицензия

Проект распространяется под лицензией **MIT**. Подробности — в файле [LICENSE](LICENSE).

---

**Автор:** [FairKill07](https://github.com/FairKill07)

Если проект оказался полезен, поставьте звезду на GitHub.
