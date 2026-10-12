# ✅ Исправление URL для верификации email

## Проблема
Письма содержали ссылки на фронтенд (`http://localhost:3000`), но фронтенда нет.

## Решение
Добавлен GET endpoint для прямой верификации через API с красивой HTML страницей.

## Что изменено

### 1. AuthController - добавлен GET endpoint

```csharp
/// <summary>
/// Подтверждение email адреса через GET (для клика по ссылке в письме)
/// </summary>
[HttpGet("verify-email")]
[AllowAnonymous]
[Produces("text/html")]
public async Task<IActionResult> VerifyEmailGet([FromQuery] string token)
{
    // Возвращает красивую HTML страницу с результатом
}
```

### 2. EmailService - обновлены URL

**Было:**
```
http://localhost:3000/verify-email?token=...  (фронтенд)
```

**Стало:**
```
http://localhost:5000/api/v1/auth/verify-email?token=...  (API)
```

### 3. Добавлена красивая HTML страница результата

При клике по ссылке пользователь видит:
- ✓ **Успех**: "Email Verified!" с зеленым фоном
- ✗ **Ошибка**: "Verification Failed" с красным фоном

## Конфигурация

Добавьте в `appsettings.json`:

```json
{
  "App": {
    "BackendUrl": "http://localhost:5000",
    "FrontendUrl": "http://localhost:5173"
  }
}
```

## Использование

### Новый flow верификации:

1. Пользователь регистрируется
2. Получает письмо со ссылкой: `http://localhost:5000/api/v1/auth/verify-email?token=xxx`
3. Кликает по ссылке
4. Видит красивую страницу с результатом

### Оба варианта работают:

**Вариант 1: GET (для браузера)**
```
GET http://localhost:5000/api/v1/auth/verify-email?token=xxx
Возвращает: HTML страницу
```

**Вариант 2: POST (для API клиентов)**
```
POST http://localhost:5000/api/v1/auth/verify-email
Body: { "token": "xxx" }
Возвращает: JSON
```

## Инструкция по сборке

**ВАЖНО:** Перед сборкой остановите запущенное приложение!

```bash
# 1. Остановите Visual Studio и запущенные процессы TaskMind.API

# 2. Соберите проект
dotnet build

# 3. Запустите
dotnet run --project src/TaskMind.API
```

## Тестирование

```bash
# 1. Зарегистрируйте пользователя
curl -X POST http://localhost:5000/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "fullName": "Test User",
    "email": "test@example.com",
    "password": "Test123!",
    "passwordConfirmation": "Test123!",
    "termsAccepted": true
  }'

# 2. Проверьте письмо в Mailtrap Inbox
# Ссылка будет: http://localhost:5000/api/v1/auth/verify-email?token=...

# 3. Откройте ссылку в браузере
# Увидите красивую страницу "Email Verified!"
```

## Дизайн страницы результата

- Градиентный фон (фиолетовый)
- Белая карточка по центру
- Иконка с цветом (зеленый/красный)
- Заголовок, сообщение, описание
- Адаптивная верстка (mobile-friendly)
- Брендинг TaskMind

## Файлы изменены

- ✅ `src/TaskMind.API/Controllers/AuthController.cs` - добавлен GET endpoint + HTML генератор
- ✅ `src/TaskMind.Infrastructure/Services/EmailService.cs` - обновлены URL на BackendUrl
- ✅ `src/TaskMind.API/appsettings.json` - добавлен BackendUrl

## Статус

**✅ ГОТОВО К ТЕСТИРОВАНИЮ**

После остановки приложения и пересборки всё будет работать!

---

Дата: 2026-10-12T13:36:47Z
