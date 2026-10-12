# ⚠️ ВАЖНОЕ ИСПРАВЛЕНИЕ - Password Reset URL

**Дата:** 2026-10-12T14:06:13Z  
**Проблема:** 404 Not Found на `/reset-password-confirm`

---

## 🔍 Обнаруженная проблема

При клике на ссылку сброса пароля из письма:
```
http://localhost:5062/api/v1/auth/reset-password-confirm?token=xxx
```

Получаете **404 Not Found**, потому что такого endpoint не существует.

---

## 🛠️ Текущее решение

### Изменено в EmailService.cs:

**Было (неправильно):**
```csharp
var resetUrl = $"{_configuration["App:BackendUrl"]}/api/v1/auth/reset-password-confirm?token={token}";
```

**Стало (правильно):**
```csharp
var resetUrl = $"{_configuration["App:FrontendUrl"]}/reset-password?token={token}";
```

Теперь ссылка ведет на фронтенд: `http://localhost:5173/reset-password?token=xxx`

---

## ✅ Варианты использования

### Вариант 1: С фронтендом (рекомендуется)

Когда у вас будет фронтенд на порту 5173:
1. Пользователь кликает по ссылке из письма
2. Открывается страница `/reset-password?token=xxx`
3. Пользователь вводит новый пароль
4. Фронтенд отправляет POST на API:

```javascript
POST http://localhost:5062/api/v1/auth/reset-password
{
  "token": "xxx",
  "newPassword": "NewPassword123!",
  "newPasswordConfirmation": "NewPassword123!"
}
```

### Вариант 2: Без фронтенда (текущий)

Используйте токен из письма напрямую через API:

```powershell
# Скопируйте токен из URL письма
$token = "2caa087f-63ed-4129-b4e6-def1872dc3d5"

# Выполните reset
$body = @{
    token = $token
    newPassword = "NewPassword123!"
    newPasswordConfirmation = "NewPassword123!"
} | ConvertTo-Json

Invoke-RestMethod `
    -Uri "http://localhost:5062/api/v1/auth/reset-password" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

### Вариант 3: Временная HTML страница

Можно добавить информационную страницу, которая покажет инструкцию.

---

## 🔄 Что нужно сделать сейчас

### 1. Перезапустите приложение

Чтобы изменения вступили в силу:
```bash
# Остановите приложение (Ctrl+C)
dotnet run --project src/TaskMind.API
```

### 2. Используйте токен из письма

Токен из вашего URL: `2caa087f-63ed-4129-b4e6-def1872dc3d5`

Выполните reset через API:
```powershell
$body = @{
    token = "2caa087f-63ed-4129-b4e6-def1872dc3d5"
    newPassword = "NewSecure123!"
    newPasswordConfirmation = "NewSecure123!"
} | ConvertTo-Json

Invoke-RestMethod `
    -Uri "http://localhost:5062/api/v1/auth/reset-password" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

### 3. Проверьте, что работает

После успешного сброса залогиньтесь с новым паролем:
```powershell
$loginBody = @{
    email = "finaltest@example.com"
    password = "NewSecure123!"
    rememberMe = $false
} | ConvertTo-Json

Invoke-RestMethod `
    -Uri "http://localhost:5062/api/v1/auth/login" `
    -Method Post `
    -Body $loginBody `
    -ContentType "application/json"
```

---

## 📝 Альтернатива: Добавить информационную страницу

Если хотите, чтобы ссылка из письма открывала страницу с инструкцией, я могу добавить временный HTML endpoint.

Хотите, чтобы я добавил такой endpoint?

---

## ✅ Статус

- ✅ Проблема идентифицирована
- ✅ URL в EmailService исправлен
- ✅ Проект собран успешно
- ⏳ Требуется перезапуск приложения
- ⏳ Требуется ручное использование токена через API

---

**Рекомендация:** Для production обязательно нужен фронтенд, который будет обрабатывать эти ссылки.

Для текущего тестирования используйте токен напрямую через API (см. Вариант 2 выше).
