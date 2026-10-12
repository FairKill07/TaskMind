# TaskMind Backend - MVP

Личный веб-планировщик с задачами, календарем и аналитикой продуктивности.

## Технологический стек

- **.NET 10**
- **PostgreSQL** - основная БД
- **EF Core 10** - ORM + Migrations
- **MediatR** - CQRS паттерн
- **FluentValidation** - валидация входных данных
- **BCrypt.Net** - хеширование паролей
- **JWT** - аутентификация

## Архитектура

Проект построен на принципах **Clean Architecture**:

```
TaskMind/
├── src/
│   ├── TaskMind.Domain/          # Entities, Value Objects, Enums
│   ├── TaskMind.Application/     # Use Cases, Commands/Queries, Interfaces
│   ├── TaskMind.Infrastructure/  # EF Core, Repositories, Services
│   └── TaskMind.API/             # Controllers, Middleware, Configuration
```

### Основные принципы

- **SOLID** - соблюдение всех принципов
- **Result Pattern** - вместо исключений для бизнес-ошибок
- **Repository Pattern** - абстракция над EF Core
- **Value Objects** - Email, Color, TimeRange
- **No overengineering** - только необходимый функционал

## Структура базы данных

### Основные таблицы

- **users** - пользователи
- **tasks** - задачи с подзадачами и тегами
- **subtasks** - подзадачи
- **tags** - теги пользователя
- **categories** - предустановленные категории (read-only)
- **events** - события календаря
- **appearance_settings** - настройки внешнего вида
- **refresh_tokens** - JWT refresh токены
- **password_reset_tokens** - токены сброса пароля
- **email_verification_tokens** - токены подтверждения email

## Настройка проекта

### 1. Требования

- .NET 10 SDK
- PostgreSQL 14+
- IDE: Visual Studio 2022 / Rider / VS Code

### 2. Клонирование и установка

```bash
git clone <repository-url>
cd TaskMind
dotnet restore
```

### 3. Настройка переменных окружения

Для безопасного хранения credentials используйте **User Secrets** (рекомендуется для разработки):

```bash
cd src/TaskMind.API

# Инициализация User Secrets
dotnet user-secrets init

# Настройка подключения к БД
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=taskmind;Username=postgres;Password=your_password"

# Настройка JWT
dotnet user-secrets set "Jwt:SecretKey" "your-super-secret-key-min-32-characters"

# Настройка Email (Mailtrap Sandbox)
dotnet user-secrets set "Email:Sandbox:Username" "your_mailtrap_username"
dotnet user-secrets set "Email:Sandbox:Password" "your_mailtrap_password"
```

Альтернативно, скопируйте `.env.example` в `.env` и заполните значения. 

📖 **Подробнее:** см. `docs/ENVIRONMENT_SETUP.md`

### 4. Создание миграций и БД

```bash
# Установить EF Core Tools (если не установлено)
dotnet tool install --global dotnet-ef

# Создать миграцию
dotnet ef migrations add InitialCreate --project src/TaskMind.Infrastructure --startup-project src/TaskMind.API

# Применить миграцию
dotnet ef database update --project src/TaskMind.Infrastructure --startup-project src/TaskMind.API
```

### 5. Запуск проекта

```bash
cd src/TaskMind.API
dotnet run
```

API будет доступно по адресу: `https://localhost:5001`  
Swagger UI: `https://localhost:5001/swagger`

## Конфигурация

### JWT настройки

```json
"Jwt": {
  "SecretKey": "минимум-32-символа-для-безопасности",
  "Issuer": "TaskMind",
  "Audience": "TaskMind",
  "AccessTokenExpirationMinutes": "15"
}
```

### Email настройки (SMTP)

```json
"Email": {
  "SmtpHost": "localhost",
  "SmtpPort": "587",
  "SmtpUsername": "",
  "SmtpPassword": "",
  "FromEmail": "noreply@taskmind.com",
  "FromName": "TaskMind"
}
```

### CORS настройки

```json
"Cors": {
  "AllowedOrigins": [
    "http://localhost:3000",
    "http://localhost:5173"
  ]
}
```

## API Endpoints (MVP)

### Auth (`/api/v1/auth`)
- `POST /register` - регистрация
- `POST /verify-email` - подтверждение email
- `POST /resend-verification` - повторная отправка письма
- `POST /login` - вход
- `POST /refresh` - обновление токенов
- `POST /logout` - выход
- `POST /forgot-password` - запрос сброса пароля
- `POST /reset-password` - сброс пароля

### User (`/api/v1/user`)
- `GET /profile` - профиль
- `PATCH /profile` - обновление профиля
- `POST /change-password` - смена пароля
- `DELETE /account` - удаление аккаунта
- `GET /appearance` - настройки внешнего вида
- `PATCH /appearance` - обновление настроек

### Dashboard (`/api/v1/dashboard`)
- `GET /summary?date=` - сводка дня

### Tasks (`/api/v1/tasks`)
- `GET /` - список задач (с фильтрами)
- `POST /` - создание задачи
- `GET /{id}` - получение задачи
- `PATCH /{id}` - обновление задачи
- `DELETE /{id}` - удаление задачи
- `POST /{id}/subtasks` - добавление подзадачи
- `PATCH /subtasks/{id}` - обновление подзадачи
- `DELETE /subtasks/{id}` - удаление подзадачи

### Categories (`/api/v1/categories`)
- `GET /` - список категорий (read-only)

### Tags (`/api/v1/tags`)
- `GET /?search=` - поиск тегов

### Events (`/api/v1/events`)
- `GET /?start_date=&end_date=` - события за период
- `POST /` - создание события
- `PATCH /{id}` - обновление события
- `DELETE /{id}` - удаление события

### Analytics (`/api/v1/analytics`)
- `GET /summary?period=` - общая статистика
- `GET /completion-chart?period=` - график выполнения
- `GET /daily-load?period=` - нагрузка по дням
- `GET /by-category?period=` - распределение по категориям

## Бизнес-логика

### Статусы задач
- `todo` - к выполнению
- `in_progress` - в работе
- `done` - выполнено

### Приоритеты
- `low` - низкий
- `medium` - средний (по умолчанию)
- `high` - высокий

### Прогресс задачи
- Если есть подзадачи: `(завершенные / всего) × 100%`
- Если подзадач нет: `100%` если done, иначе `0%`

### Просрочка (overdue)
Задача просрочена если: `due_at < now && status != done`

### Day Load (нагрузка дня)
```
day_load_percent = Σ(estimated_time_minutes задач дня) / (рабочие_часы_в_минутах) × 100
```
Учитываются все задачи дня независимо от статуса.

### Рабочие часы
По умолчанию: 09:00 - 18:00 (9 часов = 540 минут)

## Seed данных

### Категории (предустановленные)
После первой миграции будут созданы категории:
- Design (Blue)
- Development (Green)
- Analytics (Purple)
- Mobile (Orange)
- Backend (Indigo)
- Thesis (Red)
- Classes (Yellow)
- Sport (Teal)

### Палитра цветов
Доступные цвета для категорий, событий и акцента:
`Blue, Green, Red, Yellow, Purple, Pink, Indigo, Teal, Orange, Gray`

## Безопасность

### Пароли
- Минимум 8 символов
- Хеширование: BCrypt (cost factor 11)
- Хранится только хеш

### JWT Токены
- **Access token**: 15 минут (short-lived)
- **Refresh token**: 7 дней (30 дней с remember_me)
- Refresh токен хранится в БД как хеш
- Автоматическая ротация при обновлении

### Email верификация
- Обязательна для входа
- Токен действителен 24 часа
- Одноразовый

### Сброс пароля
- Токен действителен 1 час
- Одноразовый
- Все refresh токены отзываются при смене пароля

## Что НЕ входит в MVP

❌ Командная работа, workspace, проекты  
❌ OAuth (Google, GitHub)  
❌ Интеграции (Calendar, Slack, Telegram)  
❌ Подписки и биллинг  
❌ AI функции (будут в этапе 2)  
❌ Зависимости между задачами  
❌ Soft-delete  
❌ Экспорт данных  
❌ Real-time (WebSocket/SSE)  
❌ Уведомления push/email о задачах  

## Разработка

### Структура команд/запросов (MediatR)

Пример команды:
```csharp
// Application/Features/Auth/Commands/Register/RegisterCommand.cs
public record RegisterCommand(
    string FullName,
    string Email,
    string Password,
    string PasswordConfirmation
) : IRequest<Result<RegisterResponse>>;
```

Пример обработчика:
```csharp
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    // Dependency injection
    // Логика команды
    // Возврат Result<T>
}
```

### Валидация (FluentValidation)

```csharp
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).MinimumLength(8);
        // ...
    }
}
```

### Result Pattern

```csharp
// Success
return Result.Success(data);

// Failure
return Result.Failure<T>(Error.Validation("Invalid input"));

// Типы ошибок
Error.NotFound("User", userId)
Error.Validation("Password too short")
Error.Conflict("Email already exists")
Error.Unauthorized()
Error.Forbidden()
Error.Internal()
```

## Roadmap

### ✅ Фаза 1: Фундамент (ВЫПОЛНЕНО)
- [x] Структура проекта (Clean Architecture)
- [x] Domain слой (Entities, Value Objects, Enums)
- [x] Application слой (Interfaces, Result Pattern)
- [x] Infrastructure слой (EF Core, Repositories, Services)
- [x] API слой (Program.cs, Configuration)

### 🚧 Фаза 2: Auth система (СЛЕДУЮЩЕЕ)
- [ ] JWT сервис с refresh ротацией
- [ ] Email верификация
- [ ] Сброс пароля
- [ ] Rate limiting для auth endpoints

### ⏳ Фаза 3-7: MVP Features
- [ ] User & Settings
- [ ] Tasks CRUD
- [ ] Calendar & Events
- [ ] Analytics
- [ ] Dashboard

### 🔮 Этап 2: AI Functions (после MVP)
- [ ] AI Assistant Chat
- [ ] Task Breakdown
- [ ] Rescheduling
- [ ] Daily Insight
- [ ] Planner

## Документация

- 📖 [README.md](README.md) - основная документация
- 🧪 [TESTING_GUIDE.md](TESTING_GUIDE.md) - руководство по тестированию API
- 📧 [docs/EMAIL_SETUP.md](docs/EMAIL_SETUP.md) - настройка email-сервиса (Mailtrap)
- 🔐 [docs/ENVIRONMENT_SETUP.md](docs/ENVIRONMENT_SETUP.md) - настройка переменных окружения
- 📝 [.env.example](.env.example) - пример файла переменных окружения

## Контакты и поддержка

Вопросы и предложения: [укажите контакты]

## Лицензия

[Укажите лицензию]
