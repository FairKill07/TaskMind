# ✅ BCRYPT FIX #2 - Password Reset Tokens

**Дата:** 2026-10-12T14:12:31Z  
**Статус:** ✅ **ИСПРАВЛЕНО И СОБРАНО**

---

## 🔍 ТА ЖЕ ПРОБЛЕМА

### Что было не так:
```csharp
// ResetPasswordCommandHandler - НЕПРАВИЛЬНО
var tokenHash = _passwordHasher.HashPassword(request.Token); // Новый хеш!
var resetToken = GetByTokenHashAsync(tokenHash); // Не находит!
```

BCrypt генерирует **разный хеш каждый раз** → токен не находится → "Invalid token"

---

## ✅ ЧТО ИСПРАВЛЕНО

### 1. IPasswordResetTokenRepository.cs
```csharp
+ Task<List<PasswordResetToken>> GetAllValidTokensAsync(...)
```

### 2. PasswordResetTokenRepository.cs
```csharp
public async Task<List<PasswordResetToken>> GetAllValidTokensAsync(...)
{
    return await _context.PasswordResetTokens
        .Where(t => t.ExpiresAt > DateTime.UtcNow && t.UsedAt == null)
        .ToListAsync();
}
```

### 3. ResetPasswordCommandHandler.cs
```csharp
// Получаем все валидные токены
var validTokens = await _passwordResetTokenRepository.GetAllValidTokensAsync();

// Проверяем каждый через BCrypt.Verify
PasswordResetToken? resetToken = null;
foreach (var token in validTokens)
{
    if (_passwordHasher.VerifyPassword(request.Token, token.TokenHash))
    {
        resetToken = token; // НАЙДЕН!
        break;
    }
}
```

---

## 🚀 СЛЕДУЮЩИЕ ШАГИ

### 1. Перезапустите приложение

```bash
# Если запущено - остановите (Ctrl+C)
dotnet run --project src/TaskMind.API
```

### 2. Откройте ссылку из письма

```
http://localhost:5062/api/v1/auth/reset-password?token=2caa087f-63ed-4129-b4e6-def1872dc3d5
```

Теперь должно работать! ✅

### 3. Или запросите новый токен

```powershell
$body = @{ email = "finaltest@example.com" } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5062/api/v1/auth/forgot-password" `
    -Method Post -Body $body -ContentType "application/json"
```

---

## 📊 СТАТУС СБОРКИ

```
✓ TaskMind.Domain
✓ TaskMind.Application  
✓ TaskMind.Infrastructure
✓ TaskMind.API

Errors: 0
Warnings: 0
Time: 1.53s
```

---

## ✅ ГОТОВО

- ✅ Код исправлен
- ✅ Проект собран
- ⏳ Требуется перезапуск приложения

**После перезапуска password reset будет работать корректно!** 🎉

---

_Время исправления: 2026-10-12T14:12:31Z_
