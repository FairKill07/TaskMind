# 🧪 TaskMind Auth API - Полное тестирование

## Статус приложения
✅ **Приложение запущено на http://localhost:5062**

## Ручное тестирование через Postman/Bruno/Insomnia

### 1️⃣ Регистрация пользователя

```http
POST http://localhost:5062/api/v1/auth/register
Content-Type: application/json

{
  "fullName": "Test User",
  "email": "test123@example.com",
  "password": "Test123!",
  "passwordConfirmation": "Test123!",
  "termsAccepted": true
}
```

**Ожидаемый ответ:**
```json
{
  "userId": "guid",
  "email": "test123@example.com",
  "message": "Registration successful. Please check your email to verify your account."
}
```

### 2️⃣ Проверка письма

1. Откройте https://mailtrap.io/inboxes
2. Найдите письмо "Verify your email address"
3. Скопируйте токен из URL: `http://localhost:5062/api/v1/auth/verify-email?token=XXXXXX`

### 3️⃣ Верификация Email (GET - клик по ссылке)

```http
GET http://localhost:5062/api/v1/auth/verify-email?token=ВАХХХ-ТОКЕН
```

**Или через POST:**
```http
POST http://localhost:5062/api/v1/auth/verify-email
Content-Type: application/json

{
  "token": "ВАШ-ТОКЕН"
}
```

**Ожидаемый ответ:**
```json
{
  "message": "Email verified successfully"
}
```

### 4️⃣ Логин

```http
POST http://localhost:5062/api/v1/auth/login
Content-Type: application/json

{
  "email": "test123@example.com",
  "password": "Test123!",
  "rememberMe": false
}
```

**Ожидаемый ответ:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "guid",
  "expiresAt": "2026-10-12T14:08:46Z",
  "user": {
    "id": "guid",
    "email": "test123@example.com",
    "fullName": "Test User",
    "emailVerified": true
  }
}
```

### 5️⃣ Refresh Token

```http
POST http://localhost:5062/api/v1/auth/refresh
Content-Type: application/json

{
  "refreshToken": "ВАШ-REFRESH-TOKEN"
}
```

### 6️⃣ Повторная отправка верификации

```http
POST http://localhost:5062/api/v1/auth/resend-verification
Content-Type: application/json

{
  "email": "test123@example.com"
}
```

### 7️⃣ Забыли пароль

```http
POST http://localhost:5062/api/v1/auth/forgot-password
Content-Type: application/json

{
  "email": "test123@example.com"
}
```

### 8️⃣ Сброс пароля

1. Проверьте Mailtrap для токена сброса пароля
2. Используйте токен:

```http
POST http://localhost:5062/api/v1/auth/reset-password
Content-Type: application/json

{
  "token": "ВАШ-RESET-TOKEN",
  "newPassword": "NewTest123!",
  "newPasswordConfirmation": "NewTest123!"
}
```

### 9️⃣ Logout

```http
POST http://localhost:5062/api/v1/auth/logout
Content-Type: application/json
Authorization: Bearer ВАШ-ACCESS-TOKEN

{
  "refreshToken": "ВАШ-REFRESH-TOKEN"
}
```

### 🔟 Health Check

```http
GET http://localhost:5062/api/v1/health
```

## Быстрое тестирование через curl

### Windows (PowerShell):

```powershell
# 1. Регистрация
$email = "test_$(Get-Random)@example.com"
$body = @{
    fullName = "Test User"
    email = $email
    password = "Test123!"
    passwordConfirmation = "Test123!"
    termsAccepted = $true
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5062/api/v1/auth/register" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"

Write-Host "User registered: $email"
Write-Host "User ID: $($response.userId)"
Write-Host "Check Mailtrap for verification email: https://mailtrap.io/inboxes"

# 2. После получения токена из письма
$verifyToken = Read-Host "Enter verification token from email"

# 3. Верификация
$verifyResponse = Invoke-RestMethod `
    -Uri "http://localhost:5062/api/v1/auth/verify-email" `
    -Method Post `
    -Body (@{token=$verifyToken} | ConvertTo-Json) `
    -ContentType "application/json"

Write-Host "Verification: $($verifyResponse.message)"

# 4. Логин
$loginBody = @{
    email = $email
    password = "Test123!"
    rememberMe = $false
} | ConvertTo-Json

$loginResponse = Invoke-RestMethod `
    -Uri "http://localhost:5062/api/v1/auth/login" `
    -Method Post `
    -Body $loginBody `
    -ContentType "application/json"

Write-Host "Login successful!"
Write-Host "Access Token: $($loginResponse.accessToken.Substring(0, 50))..."
Write-Host "User: $($loginResponse.user.fullName)"
```

### Linux/Mac (bash):

```bash
chmod +x test_auth.sh
./test_auth.sh
```

## Автоматическое тестирование

Я создал два скрипта для автоматического тестирования:

1. **test_auth.sh** - для Linux/Mac
2. **test_auth.bat** - для Windows

### Запуск (Windows):

```cmd
test_auth.bat
```

## Проверка всех сценариев

### ✅ Позитивные сценарии:
1. Регистрация нового пользователя
2. Получение письма верификации
3. Верификация email (GET и POST)
4. Логин после верификации
5. Refresh токена
6. Повторная отправка верификации
7. Запрос сброса пароля
8. Сброс пароля с токеном
9. Логин с новым паролем
10. Logout

### ❌ Негативные сценарии:
1. Регистрация с существующим email → 409 Conflict
2. Логин без верификации email → 401 Unauthorized
3. Логин с неверным паролем → 401 Unauthorized
4. Логин с неверным email → 401 Unauthorized
5. Верификация с истекшим токеном → 400 Bad Request
6. Верификация с неверным токеном → 400 Bad Request
7. Refresh с невалидным токеном → 401 Unauthorized
8. Refresh с истекшим токеном → 401 Unauthorized
9. Logout с невалидным токеном → 401 Unauthorized
10. Использование refresh токена после logout → 401 Unauthorized

## Что проверять

### 1. Регистрация
- ✅ Создается пользователь в БД
- ✅ Отправляется письмо на Mailtrap
- ✅ Токен верификации сохранен с BCrypt хешем
- ✅ EmailVerifiedAt = null

### 2. Верификация
- ✅ Токен проверяется через BCrypt.Verify
- ✅ EmailVerifiedAt устанавливается в текущую дату
- ✅ Токен помечается как использованный (UsedAt)
- ✅ GET endpoint возвращает HTML страницу
- ✅ POST endpoint возвращает JSON

### 3. Логин
- ✅ Проверка email верификации
- ✅ Проверка пароля через BCrypt
- ✅ Генерация JWT access token
- ✅ Создание refresh token в БД
- ✅ Возврат данных пользователя

### 4. Refresh Token
- ✅ Валидация refresh token
- ✅ Генерация новой пары токенов
- ✅ Инвалидация старого refresh token
- ✅ Сохранение нового refresh token

### 5. Forgot Password
- ✅ Создание токена сброса пароля
- ✅ Отправка письма на Mailtrap
- ✅ Защита от email enumeration
- ✅ TTL токена = 1 час

### 6. Reset Password
- ✅ Валидация токена через BCrypt
- ✅ Обновление пароля
- ✅ Инвалидация токена сброса
- ✅ Возможность логина с новым паролем

### 7. Logout
- ✅ Инвалидация refresh token
- ✅ Невозможность использовать токен после logout

## Логи для проверки

При запуске приложения в консоли будут видны логи:

```
info: TaskMind.Infrastructure.Services.EmailService[0]
      EmailService initialized in SANDBOX mode. Host: sandbox.smtp.mailtrap.io:2525
      
info: TaskMind.Infrastructure.Services.EmailService[0]
      Connecting to SMTP at sandbox.smtp.mailtrap.io:2525 (Mode: SANDBOX)
      
info: TaskMind.Infrastructure.Services.EmailService[0]
      Sending email to test@example.com, Subject: Verify your email address
      
info: TaskMind.Infrastructure.Services.EmailService[0]
      ✓ Email sent successfully to test@example.com. Check inbox at: https://mailtrap.io/inboxes
```

## Troubleshooting

### Приложение не запускается:
```bash
dotnet run --project src/TaskMind.API
```

### Порт занят:
Измените порт в `launchSettings.json` или убейте процесс на порту 5062

### Письма не приходят:
1. Проверьте Sandbox credentials в `appsettings.json`
2. Проверьте логи приложения
3. Проверьте Mailtrap inbox: https://mailtrap.io/inboxes

### Токен не валидируется:
1. Убедитесь, что приложение перезапущено после последних изменений
2. Используйте НОВЫЙ токен из НОВОГО письма
3. Старые токены не будут работать

## Итог

Все endpoints Auth готовы к тестированию:

✅ POST /api/v1/auth/register  
✅ GET /api/v1/auth/verify-email?token=xxx  
✅ POST /api/v1/auth/verify-email  
✅ POST /api/v1/auth/resend-verification  
✅ POST /api/v1/auth/login  
✅ POST /api/v1/auth/refresh  
✅ POST /api/v1/auth/forgot-password  
✅ POST /api/v1/auth/reset-password  
✅ POST /api/v1/auth/logout  
✅ GET /api/v1/health  

**Приложение работает на http://localhost:5062** 🚀

Начинайте тестирование с регистрации нового пользователя!
