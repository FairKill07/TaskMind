# 🎯 TaskMind Backend API

> Личный веб-планировщик с задачами, календарем и аналитикой продуктивности

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

---

## 📋 Содержание

- [О проекте](#-о-проекте)
- [Технологический стек](#-технологический-стек)
- [Архитектура](#-архитектура)
- [Быстрый старт](#-быстрый-старт)
- [Docker развертывание](#-docker-развертывание)
- [API Endpoints](#-api-endpoints)
- [Конфигурация](#-конфигурация)
- [Безопасность](#-безопасность)
- [Документация](#-документация)

---

## 🚀 О проекте

TaskMind - это современный RESTful API для управления личной продуктивностью. Проект построен с использованием лучших практик разработки и готов к production deployment.

### Основные возможности

✅ **Управление задачами** - создание, редактирование, фильтрация с поддержкой подзадач и тегов  
✅ **Календарь событий** - планирование дня с учетом рабочих часов  
✅ **Аналитика** - отслеживание продуктивности и статистика выполнения  
✅ **Dashboard** - сводка дня с метриками загрузки  
✅ **Аутентификация** - JWT с refresh токенами и email верификацией  
✅ **User Settings** - персонализация профиля и внешнего вида  

---

## 🛠 Технологический стек

### Backend
- **[.NET 10](https://dotnet.microsoft.com/)** - последняя LTS версия платформы
- **[ASP.NET Core](https://docs.microsoft.com/aspnet/core/)** - веб-фреймворк
- **[EF Core 10](https://docs.microsoft.com/ef/core/)** - ORM + Migrations
- **[PostgreSQL 16](https://www.postgresql.org/)** - реляционная СУБД

### Паттерны и библиотеки
- **[MediatR](https://github.com/jbogard/MediatR)** - CQRS паттерн
- **[FluentValidation](https://fluentvalidation.net/)** - валидация входных данных
- **[BCrypt.Net](https://github.com/BcryptNet/bcrypt.net)** - хеширование паролей (cost factor 11)
- **JWT Bearer** - токен-based аутентификация

### DevOps
- **Docker** - контейнеризация
- **Docker Compose** - оркестрация сервисов
- **Health Checks** - мониторинг состояния

---

## 🏗 Архитектура

Проект построен на принципах **Clean Architecture** и **Domain-Driven Design**:

```
TaskMind/
├── src/
│   ├── TaskMind.Domain/          # 🎯 Domain Layer
│   │   ├── Entities/             # Сущности (User, Task, Event)
│   │   ├── ValueObjects/         # Value Objects (Email, Color)
│   │   ├── Enums/                # Перечисления (Status, Priority)
│   │   └── Common/               # Базовые классы
│   │
│   ├── TaskMind.Application/     # 🎮 Application Layer
│   │   ├── Common/               # Интерфейсы, Result Pattern
│   │   ├── Features/             # Use Cases (Commands/Queries)
│   │   │   ├── Auth/            # Аутентификация
│   │   │   ├── Tasks/           # Управление задачами
│   │   │   ├── Events/          # Календарь
│   │   │   ├── Dashboard/       # Метрики
│   │   │   └── Analytics/       # Статистика
│   │   └── DTOs/                # Data Transfer Objects
│   │
│   ├── TaskMind.Infrastructure/  # 🔧 Infrastructure Layer
│   │   ├── Persistence/         # EF Core DbContext
│   │   ├── Repositories/        # Реализация репозиториев
│   │   ├── Services/            # Email, Hashing, JWT
│   │   └── Migrations/          # Database миграции
│   │
│   └── TaskMind.API/            # 🌐 Presentation Layer
│       ├── Controllers/         # REST контроллеры
│       ├── Middleware/          # Exception handling
│       ├── Program.cs           # Entry point
│       └── Startup.cs           # Service configuration
│
├── docs/                        # 📚 Документация
├── Dockerfile                   # 🐳 Docker образ
└── docker-compose.yml          # Оркестрация
```

### Ключевые принципы

- **SOLID** - все принципы соблюдены
- **CQRS** - разделение команд и запросов через MediatR
- **Result Pattern** - типобезопасная обработка ошибок вместо исключений
- **Repository Pattern** - абстракция над EF Core
- **Value Objects** - инкапсуляция бизнес-логики (Email, Color, TimeRange)
- **Dependency Injection** - встроенный IoC контейнер
- **Separation of Concerns** - чистое разделение слоев

---

## ⚡ Быстрый старт

### Требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL 14+](https://www.postgresql.org/download/)
- (Опционально) [Docker](https://www.docker.com/) для контейнеризации

### 1. Клонирование репозитория

```bash
git clone https://github.com/your-username/taskmind-api.git
cd taskmind-api
```

### 2. Настройка базы данных

#### Через User Secrets (рекомендуется для разработки)

```bash
cd src/TaskMind.API

# Инициализация
dotnet user-secrets init

# Подключение к БД
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=your_password"

# JWT Secret Key (минимум 32 символа)
dotnet user-secrets set "Jwt:SecretKey" "your-super-secret-key-change-this-in-production-min-32-characters-long"

# Email (Mailtrap Sandbox)
dotnet user-secrets set "Email:Sandbox:Username" "your-mailtrap-username"
dotnet user-secrets set "Email:Sandbox:Password" "your-mailtrap-password"
```

#### Через .env файл

```bash
# Скопировать шаблон
cp .env.example .env

# Отредактировать .env с вашими настройками
```

📖 **Подробнее**: [`docs/ENVIRONMENT_SETUP.md`](docs/ENVIRONMENT_SETUP.md)

### 3. Применение миграций

```bash
# Установить EF Core Tools (если не установлено)
dotnet tool install --global dotnet-ef

# Применить миграции
dotnet ef database update --project src/TaskMind.Infrastructure --startup-project src/TaskMind.API
```

### 4. Запуск приложения

```bash
cd src/TaskMind.API
dotnet run
```

API будет доступно по адресу:
- **API**: http://localhost:5062
- **Swagger UI**: http://localhost:5062/swagger
- **Health Check**: http://localhost:5062/health

---

## 🐳 Docker развертывание

### Быстрый старт с Docker Compose

```bash
# 1. Скопировать шаблон переменных окружения
cp .env.docker .env

# 2. Отредактировать .env (установить пароли, JWT секрет, email credentials)
nano .env

# 3. Запустить все сервисы
docker-compose up -d

# 4. Просмотр логов
docker-compose logs -f api

# 5. Применить миграции
docker-compose exec api dotnet ef database update
```

API будет доступно по адресу: http://localhost:5062

### Настройка портов

Отредактируйте `.env`:

```env
API_PORT=8080        # Изменить порт API
DB_PORT=5433         # Изменить порт PostgreSQL
```

### Управление контейнерами

```bash
# Остановка
docker-compose stop

# Перезапуск
docker-compose restart

# Удаление (с сохранением данных)
docker-compose down

# Удаление включая volumes (удалит БД!)
docker-compose down -v
```

📖 **Полное руководство**: [`docs/DOCKER_DEPLOYMENT.md`](docs/DOCKER_DEPLOYMENT.md)

---

## 📡 API Endpoints

### 🔐 Authentication (`/api/v1/auth`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/register` | Регистрация нового пользователя |
| GET | `/verify-email` | Подтверждение email (из письма) |
| POST | `/verify-email` | Повторная отправка кода |
| POST | `/resend-verification` | Повторная отправка письма |
| POST | `/login` | Вход в систему |
| POST | `/refresh-token` | Обновление токенов |
| POST | `/logout` | Выход из системы |
| POST | `/forgot-password` | Запрос на сброс пароля |
| POST | `/reset-password` | Сброс пароля |

### 👤 User Profile (`/api/v1/user`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/profile` | Получить профиль |
| PATCH | `/profile` | Обновить профиль (имя, рабочие часы) |
| POST | `/change-password` | Изменить пароль |
| DELETE | `/account` | Удалить аккаунт |
| GET | `/appearance` | Получить настройки внешнего вида |
| PATCH | `/appearance` | Обновить тему и акцент |

### 📊 Dashboard (`/api/v1/dashboard`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/summary?date=` | Сводка дня (загрузка, приоритеты, дедлайны) |

### ✅ Tasks (`/api/v1/tasks`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Список задач с фильтрами |
| POST | `/` | Создать задачу |
| GET | `/{id}` | Получить задачу по ID |
| PATCH | `/{id}` | Обновить задачу |
| DELETE | `/{id}` | Удалить задачу |
| POST | `/{id}/subtasks` | Добавить подзадачу |
| PATCH | `/subtasks/{id}` | Обновить подзадачу |
| DELETE | `/subtasks/{id}` | Удалить подзадачу |

**Фильтры для GET /tasks:**
- `status` - Todo / InProgress / Done / Review
- `priority` - Low / Medium / High
- `categoryId` - GUID категории
- `tag` - название тега
- `isOverdue` - true/false
- `search` - поиск в title и description
- `sortBy` - dueAt / priority / title / createdAt
- `now` - текущее время для расчета overdue

### 🏷️ Categories (`/api/v1/categories`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Список предустановленных категорий (read-only) |

**Доступные категории:**
- Design (Blue), Development (Green), Analytics (Purple), Mobile (Orange)
- Backend (Indigo), Thesis (Red), Classes (Yellow), Sport (Teal)

### 🔖 Tags (`/api/v1/tags`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/?search=` | Поиск тегов (autocomplete) |

### 📅 Calendar Events (`/api/v1/events`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/?start_date=&end_date=` | События за период |
| POST | `/` | Создать событие |
| PATCH | `/{id}` | Обновить событие |
| DELETE | `/{id}` | Удалить событие |

### 📈 Analytics (`/api/v1/analytics`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/summary?period=` | Общая статистика |
| GET | `/completion-chart?period=` | График выполнения задач |
| GET | `/daily-load?period=` | Загрузка по дням |
| GET | `/by-category?period=` | Распределение по категориям |

**Periods:** `day`, `week`, `month`, `year`

---

## ⚙️ Конфигурация

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "SecretKey": "your-secret-key-min-32-characters",
    "Issuer": "TaskMind",
    "Audience": "TaskMind",
    "AccessTokenExpirationMinutes": "15"
  },
  "RefreshToken": {
    "ExpirationDays": "7",
    "RememberMeExpirationDays": "30"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "http://localhost:5173"
    ]
  }
}
```

### Переменные окружения

Для Docker/Production используйте переменные окружения:

```bash
# Database
DATABASE_URL=Host=postgres;Port=5432;Database=task_mind;Username=postgres;Password=secure_password

# JWT
JWT_SECRET_KEY=your-super-secret-key-change-this-in-production-min-32-characters-long

# Email
EMAIL_FROM=noreply@taskmind.com
SMTP_HOST=smtp.mailtrap.io
SMTP_PORT=587
SMTP_USERNAME=your-username
SMTP_API_TOKEN=your-token

# App URLs
FRONTEND_URL=https://app.taskmind.com
BACKEND_URL=https://api.taskmind.com

# CORS
CORS_ALLOWED_ORIGINS=https://app.taskmind.com,https://admin.taskmind.com
```

---

## 🔒 Безопасность

### Пароли
- **Минимальная длина**: 8 символов
- **Хеширование**: BCrypt (cost factor 11)
- **Хранение**: только хеш, оригинальный пароль не сохраняется

### JWT Токены
- **Access Token**: 15 минут (short-lived)
- **Refresh Token**: 7 дней (30 дней с `remember_me`)
- **Хранение**: Refresh токены хешируются через BCrypt
- **Ротация**: автоматическая при обновлении
- **Отзыв**: все токены отзываются при смене пароля

### Email верификация
- **Обязательна** для входа в систему
- **Срок действия**: 24 часа
- **Одноразовый**: токен удаляется после использования

### Сброс пароля
- **Срок действия**: 1 час
- **Одноразовый**: токен удаляется после использования
- **Безопасность**: все refresh токены отзываются при смене пароля

### CORS
- Настраиваемые origins
- Поддержка credentials
- Wildcard поддержка для development

---

## 📚 Документация

- 📖 [README.md](README.md) - основная документация (этот файл)
- 🐳 [docs/DOCKER_DEPLOYMENT.md](docs/DOCKER_DEPLOYMENT.md) - развертывание в Docker
- 🔐 [docs/ENVIRONMENT_SETUP.md](docs/ENVIRONMENT_SETUP.md) - настройка переменных окружения
- 📧 [docs/EMAIL_SETUP.md](docs/EMAIL_SETUP.md) - настройка email-сервиса (Mailtrap)
- 📝 [.env.example](.env.example) - шаблон переменных окружения
- 📝 [.env.docker](.env.docker) - шаблон для Docker
- 📜 [CHANGELOG.md](CHANGELOG.md) - история изменений

---

## 🧪 Разработка

### Создание новой миграции

```bash
dotnet ef migrations add MigrationName --project src/TaskMind.Infrastructure --startup-project src/TaskMind.API
```

### Откат миграции

```bash
dotnet ef database update PreviousMigrationName --project src/TaskMind.Infrastructure --startup-project src/TaskMind.API
```

### Пример использования CQRS

**Command:**
```csharp
public record CreateTaskCommand(CreateTaskRequest Request) : IRequest<Result<TaskResponse>>;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<TaskResponse>>
{
    // Dependency injection
    // Business logic
    // Return Result<T>
}
```

**Query:**
```csharp
public record GetTasksQuery(...) : IRequest<Result<List<TaskResponse>>>;

public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, Result<List<TaskResponse>>>
{
    // Read-only logic
}
```

### Result Pattern

```csharp
// Success
return Result.Success(data);

// Failure
return Result.Failure<T>(Error.Validation("Invalid input"));

// Error types
Error.NotFound("Task", taskId)
Error.Validation("Password too short")
Error.Conflict("Email already exists")
Error.Unauthorized()
Error.Forbidden()
```

---

## 🗺️ Roadmap

### ✅ Phase 1: MVP Core (Completed)
- [x] Clean Architecture setup
- [x] Authentication & Authorization (JWT + Refresh)
- [x] User Profile & Settings
- [x] Tasks CRUD with subtasks and tags
- [x] Calendar Events
- [x] Dashboard metrics
- [x] Analytics endpoints
- [x] Docker deployment ready

### 🔮 Phase 2: Advanced Features
- [ ] OAuth (Google, GitHub)
- [ ] Real-time notifications (SignalR)
- [ ] File attachments for tasks
- [ ] Task templates
- [ ] Recurring events
- [ ] Export data (JSON, CSV)
- [ ] Mobile API optimizations

### 🤖 Phase 3: AI Integration
- [ ] AI Chat Assistant
- [ ] Smart task breakdown
- [ ] Auto-scheduling suggestions
- [ ] Daily insights generation
- [ ] Productivity predictions

---

## 📄 Лицензия

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🤝 Контакты

- **Author**: Your Name
- **Email**: your.email@example.com
- **GitHub**: [@your-username](https://github.com/your-username)
- **Issues**: [GitHub Issues](https://github.com/your-username/taskmind-api/issues)

---

<div align="center">

**Built with ❤️ using .NET 10 and Clean Architecture**

[⬆ Back to top](#-taskmind-backend-api)

</div>
