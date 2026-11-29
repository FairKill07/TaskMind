# 📝 Changelog

All notable changes to TaskMind Backend API will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.1.0] - 2026-11-28

### Added

- **Планировщик дня** — `GET /api/v1/planner/day` строит расписание с учётом рабочих часов, встреч, приоритетов, дедлайнов и перерывов.
- **AI-ассистент планировщика** — `POST /api/v1/planner/assistant` с режимами `analyze` и `suggest`.
- **Предпросмотр и применение расписания** — `/api/v1/planner/scheduling/preview` и `/apply`.
- **Диалоги ассистента** — threads, messages, apply/dismiss для карточек действий.
- **Провайдеры AI** — Google Gemini и mock-провайдер для локальной разработки.
- **Валидация AI-ответов** — `PlanValidator`, `PlanDiff` и пересчёт метрик на сервере.
- **`planVersion`** — детерминированный SHA-256 для отслеживания изменений плана.
- **Rate limiting** — не более 5 AI-запросов в минуту на пользователя.
- **Объединение запросов** — одинаковые параллельные AI-запросы выполняются один раз.
- **ProblemDetails** — коды `plan_stale`, `rate_limited`, `ai_unavailable`, `ai_timeout`.
- **Аналитика** — summary, completion chart, daily load и разбивка по категориям.
- **Тесты планировщика** — unit-тесты `DayPlanner` и интеграционные тесты ассистента на SQLite in-memory.

### Changed

- Docker Compose теперь использует единый шаблон `.env.example`.
- README переработан: добавлены архитектура, конфигурация, таблица эндпоинтов и примеры запросов.

---

## [1.0.0] - 2026-10-15

### 🎉 Initial Release - MVP Complete

Complete RESTful API for personal productivity management with tasks, calendar, and analytics.

---

## Added

### 🔐 Authentication System
- User registration with email verification
- JWT authentication (15min access + 7-30 days refresh)
- Email verification flow (24h token expiration)
- Password reset flow (1h token expiration)
- Refresh token rotation with BCrypt hashing
- Logout with token revocation
- Email enumeration protection

### 👤 User Management
- User profile management (name, working hours)
- Password change functionality
- Account deletion (with password confirmation)
- Appearance settings (theme, accent color)
- Working hours configuration (default: 09:00-18:00)

### ✅ Tasks Module
- Full CRUD operations for tasks
- Task statuses: Todo, InProgress, Done
- Priority levels: Low, Medium, High
- Subtasks with completion tracking
- Task progress calculation
- Tags system (many-to-many)
- Category assignment (predefined)
- Due date tracking with overdue detection
- Estimated time and description
- Advanced filtering:
  - By status, priority, category
  - By tag name
  - Overdue tasks
  - Text search (title, description)
- Sorting: by due date, priority, title, created date
- Time-aware overdue calculation (`now` parameter)

### 📅 Calendar Events
- Create, read, update, delete events
- Date-based filtering (start_date, end_date)
- All-day events support
- Time range events (start_time, end_time)
- Color customization
- Integration with dashboard day load

### 🏷️ Categories & Tags
- 8 predefined categories with colors:
  - Design (Blue), Development (Green)
  - Analytics (Purple), Mobile (Orange)
  - Backend (Indigo), Thesis (Red)
  - Classes (Yellow), Sport (Teal)
- User-specific tags with autocomplete search
- Tag creation on-the-fly when assigning to tasks

### 📊 Dashboard
- Daily summary endpoint
- Day load percentage calculation
- Priority tasks count (High priority, not done)
- Next deadline detection
- Current time parameter support

### 📈 Analytics
- Summary analytics (total, completed, overdue, hours)
- Completion chart (created vs completed by period)
- Daily load chart (workload distribution)
- Category breakdown (tasks and hours per category)
- Flexible period support: day, week, month, year
- Time-based filtering with `now` parameter

### 🏗️ Architecture & Infrastructure
- Clean Architecture implementation
- CQRS pattern with MediatR
- Result Pattern for error handling
- Repository Pattern over EF Core
- FluentValidation for input validation
- Value Objects (Email, Color)
- Entity Framework Core 10
- PostgreSQL 16 database
- BCrypt password hashing (cost factor 11)

### 🐳 Docker Support
- Multi-stage Dockerfile (build + runtime)
- Docker Compose orchestration
- PostgreSQL service integration
- Health checks for all services
- Environment variable configuration
- Volume persistence for database
- Network isolation
- Automatic service dependencies

### 📚 Documentation
- Comprehensive README with quick start
- Docker deployment guide
- Environment setup guide
- Email configuration guide (Mailtrap)
- API endpoint documentation
- Architecture overview
- Security best practices

### 🔧 Configuration
- Multiple appsettings files:
  - `appsettings.json` - base configuration
  - `appsettings.Development.json` - local development
  - `appsettings.Docker.json` - Docker environment
  - `appsettings.Production.json` - production ready
- User Secrets support for development
- Environment variables for Docker/production
- Flexible port configuration
- CORS policy with multi-origin support
- HTTPS redirection control

### 🛡️ Security Features
- BCrypt password hashing (cost factor 11)
- JWT token expiration headers
- Refresh token rotation
- Token revocation on password change
- Email verification required for login
- One-time use verification tokens
- Password strength validation (min 8 chars)
- CORS with credential support
- Environment-aware error responses

---

## Technical Details

### Built With
- .NET 10.0
- ASP.NET Core
- Entity Framework Core 10
- PostgreSQL 16
- MediatR 12.x
- FluentValidation 11.x
- BCrypt.Net-Next 4.x
- Npgsql.EntityFrameworkCore.PostgreSQL
- Microsoft.AspNetCore.Authentication.JwtBearer

### Database Schema
- **users** - user accounts with authentication
- **tasks** - main tasks with full metadata
- **subtasks** - task breakdown items
- **tags** - user-specific labels
- **task_tags** - many-to-many relationship
- **categories** - predefined task categories (seed data)
- **events** - calendar events
- **appearance_settings** - user UI preferences
- **refresh_tokens** - JWT refresh token store
- **email_verification_tokens** - email confirmation
- **password_reset_tokens** - password recovery

### API Endpoints Summary
- **Auth**: 8 endpoints
- **User**: 6 endpoints
- **Tasks**: 8 endpoints (including subtasks)
- **Categories**: 1 endpoint
- **Tags**: 1 endpoint
- **Events**: 4 endpoints
- **Dashboard**: 1 endpoint
- **Analytics**: 4 endpoints
- **Total**: 33 endpoints

### Code Quality
- Clean Architecture layers properly separated
- SOLID principles followed
- No circular dependencies
- Async/await throughout
- Repository abstraction
- Dependency injection
- Result Pattern (no exceptions for business errors)
- Comprehensive validation

---

## 🔮 Future Plans

### Phase 2: Advanced Features
- OAuth integration (Google, GitHub)
- Real-time notifications (SignalR)
- File attachments
- Task templates
- Recurring events
- Data export (JSON, CSV)
- Soft delete support

### Phase 3: AI Integration
- AI Chat Assistant
- Smart task breakdown
- Auto-scheduling
- Daily insights
- Productivity predictions

---

## 📦 Deployment

### Requirements
- .NET 10 SDK
- PostgreSQL 14+
- Docker (optional)

### Production Checklist
- [x] Docker support
- [x] Environment variables
- [x] Health checks
- [x] Database migrations
- [x] CORS configuration
- [x] JWT security
- [x] Error handling
- [ ] Rate limiting (future)
- [ ] API versioning (future)
- [ ] Monitoring/logging (future)

---

## 🐛 Known Issues

None at the moment. Please report issues on GitHub.

---

## 📄 License

MIT License - see LICENSE file for details

---

**Version**: 1.0.0  
**Release Date**: October 15, 2026  
**Status**: Production Ready
