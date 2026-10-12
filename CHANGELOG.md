# Changelog

Все значимые изменения в проекте TaskMind будут документированы в этом файле.

Формат основан на [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
и проект следует [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Health check endpoint с проверкой подключения к БД (`/api/v1/health/db`)
- `.env.example` - пример файла переменных окружения
- `docs/ENVIRONMENT_SETUP.md` - документация по настройке окружения
- `CHANGELOG.md` - история изменений проекта

### Changed
- Обновлен `HealthController` - добавлена реальная проверка подключения к БД
- Обновлен `TaskMind.API.http` - заменены тестовые endpoints на актуальные
- Обновлен `.gitignore` - добавлены `.env` файлы

### Removed
- Удалены 16 временных markdown файлов со статусами тестирования
- Удален TODO комментарий из `HealthController`

### Security
- Добавлены рекомендации по использованию User Secrets для разработки
- Документированы best practices для хранения credentials

## [1.0.0] - 2026-10-12

### Added
- Базовая архитектура проекта (Clean Architecture)
- Domain слой с сущностями, Value Objects, Enums
- Application слой с CQRS (MediatR), валидацией (FluentValidation)
- Infrastructure слой с EF Core, PostgreSQL, репозиториями
- API слой с JWT аутентификацией, Swagger
- Auth система:
  - Регистрация пользователей
  - Email верификация (GET и POST endpoints)
  - Повторная отправка верификации
  - Логин с JWT токенами
  - Refresh токены с ротацией
  - Forgot password flow
  - Reset password flow
  - Logout
- Email сервис с Mailtrap (MailKit):
  - Sandbox режим для разработки
  - Production режим для продакшена
  - HTML шаблоны писем
  - HTML страницы результатов
- Безопасность:
  - BCrypt хеширование паролей (cost factor 11)
  - BCrypt хеширование токенов
  - JWT токены (Access 15 мин, Refresh 7-30 дней)
  - Email enumeration protection
  - Token expiration (24h verification, 1h reset)
- Документация:
  - README.md с полным описанием проекта
  - TESTING_GUIDE.md с примерами тестирования
  - docs/EMAIL_SETUP.md с настройкой Mailtrap
  - Тестовые скрипты (test_auth.sh, test_auth.bat)

### Technical Stack
- .NET 10.0
- PostgreSQL 14+
- EF Core 10
- MediatR
- FluentValidation
- BCrypt.Net-Next 4.2.0
- MailKit 4.18.1
- MimeKit 4.18.1
- JWT Bearer Authentication

[Unreleased]: https://github.com/yourusername/taskmind/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/yourusername/taskmind/releases/tag/v1.0.0
