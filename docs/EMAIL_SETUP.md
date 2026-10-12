# Настройка Email-сервиса (Mailtrap)

## Обзор

EmailService реализован для отправки писем верификации и сброса пароля через Mailtrap SMTP API.

## Возможности

- ✅ Отправка писем верификации email
- ✅ Отправка писем сброса пароля
- ✅ Повторная отправка писем верификации
- ✅ HTML и текстовые версии писем
- ✅ Логирование отправки
- ✅ Использование MailKit для надежной отправки

## Настройка Mailtrap

### 1. Создание аккаунта

1. Зарегистрируйтесь на [mailtrap.io](https://mailtrap.io)
2. Перейдите в раздел **Email Sending** → **Sending Domains**
3. Создайте sending domain (для тестирования можно использовать demo domain)

### 2. Получение API токена

1. Перейдите в **Settings** → **API Tokens**
2. Создайте новый токен с правами на отправку
3. Скопируйте API Token

### 3. Конфигурация приложения

Добавьте токен в `appsettings.json`:

```json
{
  "Email": {
    "FromEmail": "hello@demomailtrap.com",
    "FromName": "TaskMind",
    "Mailtrap": {
      "ApiToken": "ваш-api-токен-здесь"
    }
  },
  "App": {
    "FrontendUrl": "http://localhost:3000"
  },
  "TokenExpiration": {
    "EmailVerificationHours": "24",
    "PasswordResetHours": "1"
  }
}
```

**Для продакшена** используйте переменную окружения:

```bash
export MAILTRAP_API_TOKEN="ваш-api-токен"
```

или в Docker:

```yaml
environment:
  - MAILTRAP_API_TOKEN=ваш-api-токен
```

## API Endpoints

### Регистрация с отправкой верификации

```http
POST /api/v1/auth/register
Content-Type: application/json

{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "SecurePass123!",
  "passwordConfirmation": "SecurePass123!",
  "termsAccepted": true
}
```

### Верификация email

```http
POST /api/v1/auth/verify-email
Content-Type: application/json

{
  "token": "verification-token-from-email"
}
```

### Повторная отправка верификации

```http
POST /api/v1/auth/resend-verification
Content-Type: application/json

{
  "email": "john@example.com"
}
```

### Запрос сброса пароля

```http
POST /api/v1/auth/forgot-password
Content-Type: application/json

{
  "email": "john@example.com"
}
```

### Сброс пароля

```http
POST /api/v1/auth/reset-password
Content-Type: application/json

{
  "token": "reset-token-from-email",
  "newPassword": "NewSecurePass123!",
  "newPasswordConfirmation": "NewSecurePass123!"
}
```

## Шаблоны писем

### Email Verification

**Тема:** "Verify your email address"

**Содержание:**
- Приветственное сообщение
- Кнопка "Verify Email Address"
- Альтернативная ссылка для копирования
- Информация о сроке действия (24 часа)

### Password Reset

**Тема:** "Reset your password"

**Содержание:**
- Информация о запросе сброса
- Кнопка "Reset Password"
- Альтернативная ссылка для копирования
- Информация о сроке действия (1 час)

## Технические детали

### Использованные пакеты

- **MailKit** 4.18.1 - для SMTP отправки
- **MimeKit** 4.18.1 - для создания email сообщений

### SMTP настройки Mailtrap

- **Host:** `live.smtp.mailtrap.io`
- **Port:** `587`
- **Security:** STARTTLS
- **Username:** `api`
- **Password:** API Token

### Логирование

Все операции отправки логируются:

```
✓ Email sent successfully to user@example.com. Check logs at: https://mailtrap.io/sending/email_logs
```

При ошибках:

```
✗ Exception while sending email to user@example.com
```

## Безопасность

### Предотвращение перечисления email

Для endpoint'ов `/resend-verification` и `/forgot-password` всегда возвращается успешный ответ, даже если email не существует в системе. Это предотвращает определение существующих аккаунтов.

### Хранение токенов

- Токены хранятся в виде BCrypt хэшей
- Автоматическая очистка истекших токенов
- Токены верификации действуют 24 часа
- Токены сброса пароля действуют 1 час

### Переменные окружения

Для продакшена **обязательно** используйте переменную окружения `MAILTRAP_API_TOKEN` вместо хранения токена в конфигурационном файле.

## Мониторинг

Проверяйте логи отправки в Mailtrap Dashboard:
https://mailtrap.io/sending/email_logs

Там можно увидеть:
- Статус доставки
- Открытия и клики
- Bounce и жалобы
- Детали SMTP транзакций

## Troubleshooting

### Письма не отправляются

1. Проверьте, что API токен правильно настроен
2. Проверьте логи приложения на наличие ошибок
3. Убедитесь, что sending domain настроен в Mailtrap
4. Проверьте, что используется правильный from-email

### Письма попадают в спам

1. Настройте SPF, DKIM и DMARC записи для вашего домена
2. Используйте verified sending domain в Mailtrap
3. Убедитесь, что from-email совпадает с доменом

### Медленная отправка

EmailService работает синхронно. Для production рекомендуется:
- Использовать фоновую очередь (Hangfire, RabbitMQ)
- Добавить retry механизм
- Реализовать rate limiting

## Дальнейшие улучшения

- [ ] Фоновая отправка через очередь
- [ ] Retry механизм при ошибках
- [ ] Шаблонизатор писем (Razor, Handlebars)
- [ ] Поддержка вложений
- [ ] Поддержка множественных получателей
- [ ] Email аналитика и метрики
- [ ] A/B тестирование писем
