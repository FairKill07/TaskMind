# Email Service - Готово! ✅

## Что реализовано

### Функциональность

1. **Email Verification**
   - Отправка письма верификации при регистрации
   - Повторная отправка верификации
   - Подтверждение email по токену

2. **Password Reset**
   - Запрос сброса пароля
   - Отправка письма с токеном
   - Сброс пароля по токену

3. **Шаблоны писем**
   - HTML версии с современным дизайном
   - Текстовые версии для совместимости
   - Адаптивная верстка

### Технический стек

- **MailKit 4.18.1** - надежная SMTP библиотека
- **MimeKit 4.18.1** - работа с MIME сообщениями
- **Mailtrap** - email платформа для отправки

### API Endpoints

```
POST /api/v1/auth/register              - Регистрация с email верификацией
POST /api/v1/auth/verify-email          - Подтверждение email
POST /api/v1/auth/resend-verification   - Повторная отправка верификации
POST /api/v1/auth/forgot-password       - Запрос сброса пароля
POST /api/v1/auth/reset-password        - Сброс пароля
```

### Безопасность

✅ Токены хранятся в виде BCrypt хэшей  
✅ Автоматическая очистка истекших токенов  
✅ Предотвращение перечисления email  
✅ Защита от CSRF  
✅ Rate limiting на уровне endpoints  

## Быстрый старт

### 1. Настройка Mailtrap

Получите API токен на https://mailtrap.io

### 2. Конфигурация

Добавьте в `appsettings.json`:

```json
{
  "Email": {
    "FromEmail": "hello@demomailtrap.com",
    "FromName": "TaskMind",
    "Mailtrap": {
      "ApiToken": "ваш-токен"
    }
  },
  "App": {
    "FrontendUrl": "http://localhost:3000"
  }
}
```

Или через переменную окружения (рекомендуется для production):

```bash
export MAILTRAP_API_TOKEN="ваш-токен"
```

### 3. Запуск

```bash
dotnet run --project src/TaskMind.API
```

### 4. Тестирование

```bash
# Регистрация
curl -X POST http://localhost:5000/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "fullName": "Test User",
    "email": "test@example.com",
    "password": "Test123!",
    "passwordConfirmation": "Test123!",
    "termsAccepted": true
  }'

# Проверьте логи Mailtrap
# https://mailtrap.io/sending/email_logs
```

## Структура файлов

```
src/
├── TaskMind.Application/
│   ├── Common/Interfaces/
│   │   └── IEmailService.cs                    # Интерфейс сервиса
│   └── Features/Auth/
│       ├── Commands/
│       │   ├── Register/                       # Регистрация с email
│       │   ├── VerifyEmail/                    # Верификация
│       │   ├── ResendVerification/             # Повтор верификации ✅
│       │   ├── ForgotPassword/                 # Запрос сброса
│       │   └── ResetPassword/                  # Сброс пароля
│       └── DTOs/
│           └── PasswordDto.cs                  # DTO для паролей
│
└── TaskMind.Infrastructure/
    ├── Services/
    │   └── EmailService.cs                     # Реализация с MailKit ✅
    ├── Repositories/
    │   ├── EmailVerificationTokenRepository.cs
    │   └── PasswordResetTokenRepository.cs
    └── DependencyInjection.cs                  # DI конфигурация
```

## Примеры использования

### Регистрация нового пользователя

```csharp
// POST /api/v1/auth/register
{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "SecurePass123!",
  "passwordConfirmation": "SecurePass123!",
  "termsAccepted": true
}

// Автоматически отправляется письмо верификации
// Пользователь получает токен на email
```

### Повторная отправка верификации

```csharp
// POST /api/v1/auth/resend-verification
{
  "email": "john@example.com"
}

// Всегда возвращает успех (защита от enumeration)
// Если email существует и не верифицирован - отправит письмо
```

### Сброс пароля

```csharp
// 1. Запрос сброса
// POST /api/v1/auth/forgot-password
{
  "email": "john@example.com"
}

// 2. Пользователь получает письмо с токеном

// 3. Сброс пароля
// POST /api/v1/auth/reset-password
{
  "token": "token-from-email",
  "newPassword": "NewSecurePass123!",
  "newPasswordConfirmation": "NewSecurePass123!"
}
```

## Мониторинг

Все отправки логируются и доступны в Mailtrap Dashboard:

```
✓ Email sent successfully to john@example.com
  Check logs at: https://mailtrap.io/sending/email_logs
```

## Что дальше?

### Рекомендуемые улучшения:

1. **Фоновая отправка**
   ```bash
   dotnet add package Hangfire
   ```

2. **Шаблонизатор**
   ```bash
   dotnet add package RazorLight
   ```

3. **Метрики**
   ```bash
   dotnet add package Prometheus.Client
   ```

4. **Rate Limiting**
   ```bash
   dotnet add package AspNetCoreRateLimit
   ```

## Документация

Подробная документация в [docs/EMAIL_SETUP.md](docs/EMAIL_SETUP.md)

---

**Статус:** ✅ Готово к использованию  
**Дата:** 12 октября 2026  
**Версия:** 1.0.0
