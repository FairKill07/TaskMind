# 🚀 Локальный запуск через .env файл

Это руководство объясняет, как запустить проект локально (без Docker) используя `.env` файл.

---

## 📋 Требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL 14+ (установлен и запущен)
- IDE: Visual Studio 2022 / Rider / VS Code

---

## ⚡ Быстрый старт

### 1. Настройка .env файла

Скопируйте шаблон:

```bash
cp .env.example .env
```

Отредактируйте `.env`:

```env
# Database
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres

# JWT
Jwt__SecretKey=your-super-secret-key-change-this-in-production-min-32-characters-long

# Email
Email__Sandbox__Username=your-mailtrap-username
Email__Sandbox__Password=your-mailtrap-password
```

### 2. Загрузка переменных окружения

#### Windows (PowerShell)

```powershell
# Автоматическая загрузка из .env
Get-Content .env | ForEach-Object {
    if ($_ -match '^\s*([^#][^=]+)=(.*)$') {
        $name = $matches[1].Trim()
        $value = $matches[2].Trim()
        [Environment]::SetEnvironmentVariable($name, $value, "Process")
        Write-Host "Set $name"
    }
}

# Или используйте готовый скрипт
.\load-env.ps1
```

#### Linux / macOS (Bash)

```bash
# Автоматическая загрузка из .env
export $(grep -v '^#' .env | xargs)

# Или используйте скрипт
source load-env.sh
```

### 3. Применение миграций

```bash
cd src/TaskMind.API
dotnet ef database update --project ../TaskMind.Infrastructure
```

### 4. Запуск приложения

```bash
cd src/TaskMind.API
dotnet run
```

Или через Visual Studio: нажмите F5

API будет доступно:
- **API**: http://localhost:5062
- **Swagger**: http://localhost:5062/swagger
- **Health**: http://localhost:5062/health

---

## 📝 Скрипты для загрузки .env

### Windows PowerShell

Создайте файл `load-env.ps1`:

```powershell
# load-env.ps1
# Скрипт для загрузки переменных из .env файла

$envFile = ".env"

if (-not (Test-Path $envFile)) {
    Write-Error "Файл .env не найден!"
    exit 1
}

Write-Host "Загрузка переменных из $envFile..." -ForegroundColor Green

Get-Content $envFile | ForEach-Object {
    $line = $_.Trim()
    
    # Пропускаем пустые строки и комментарии
    if ($line -and -not $line.StartsWith('#')) {
        if ($line -match '^([^=]+)=(.*)$') {
            $name = $matches[1].Trim()
            $value = $matches[2].Trim()
            
            # Удаляем кавычки если есть
            $value = $value.Trim('"').Trim("'")
            
            [Environment]::SetEnvironmentVariable($name, $value, "Process")
            Write-Host "  ✓ $name" -ForegroundColor Gray
        }
    }
}

Write-Host "Переменные окружения загружены!" -ForegroundColor Green
Write-Host ""
Write-Host "Запустите приложение:" -ForegroundColor Yellow
Write-Host "  cd src/TaskMind.API" -ForegroundColor White
Write-Host "  dotnet run" -ForegroundColor White
```

Использование:

```powershell
.\load-env.ps1
cd src/TaskMind.API
dotnet run
```

### Linux / macOS Bash

Создайте файл `load-env.sh`:

```bash
#!/bin/bash
# load-env.sh
# Скрипт для загрузки переменных из .env файла

ENV_FILE=".env"

if [ ! -f "$ENV_FILE" ]; then
    echo "❌ Файл .env не найден!"
    exit 1
fi

echo "📦 Загрузка переменных из $ENV_FILE..."

# Экспорт переменных
set -a
source "$ENV_FILE"
set +a

echo "✅ Переменные окружения загружены!"
echo ""
echo "Запустите приложение:"
echo "  cd src/TaskMind.API"
echo "  dotnet run"
```

Сделайте скрипт исполняемым и запустите:

```bash
chmod +x load-env.sh
source load-env.sh
cd src/TaskMind.API
dotnet run
```

---

## 🔧 Формат .env файла

### Базовый пример

```env
# Database Connection
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres

# JWT Settings
Jwt__SecretKey=your-super-secret-key-change-this-in-production-min-32-characters-long
Jwt__Issuer=TaskMind
Jwt__Audience=TaskMind
Jwt__AccessTokenExpirationMinutes=15

# Refresh Token
RefreshToken__ExpirationDays=7
RefreshToken__RememberMeExpirationDays=30

# Email Settings
Email__UseSandbox=true
Email__FromEmail=noreply@taskmind.com
Email__FromName=TaskMind
Email__Sandbox__Host=sandbox.smtp.mailtrap.io
Email__Sandbox__Port=2525
Email__Sandbox__Username=your-mailtrap-username
Email__Sandbox__Password=your-mailtrap-password

# App URLs
App__FrontendUrl=http://localhost:3000
App__BackendUrl=http://localhost:5062

# CORS
Cors__AllowedOrigins__0=http://localhost:3000
Cors__AllowedOrigins__1=http://localhost:5173

# Token Expiration
TokenExpiration__EmailVerificationHours=24
TokenExpiration__PasswordResetHours=1

# HTTPS
UseHttpsRedirection=true
```

### Важные правила

1. **Формат переменных для .NET:**
   - Используйте двойное подчеркивание `__` для вложенности
   - `ConnectionStrings__DefaultConnection` → `appsettings.json`: `ConnectionStrings.DefaultConnection`
   - `Jwt__SecretKey` → `appsettings.json`: `Jwt.SecretKey`

2. **Массивы:**
   - Используйте индексы: `Cors__AllowedOrigins__0`, `Cors__AllowedOrigins__1`

3. **Без кавычек:**
   - Значения указывайте без кавычек
   - ✅ `Jwt__SecretKey=my-secret-key`
   - ❌ `Jwt__SecretKey="my-secret-key"`

4. **Комментарии:**
   - Используйте `#` для комментариев
   - `# Это комментарий`

---

## 🎯 Visual Studio / Rider

### Настройка через launchSettings.json

Альтернативный способ без .env файла:

**Файл:** `src/TaskMind.API/Properties/launchSettings.json`

```json
{
  "profiles": {
    "TaskMind.API": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "http://localhost:5062",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "ConnectionStrings__DefaultConnection": "Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres",
        "Jwt__SecretKey": "your-super-secret-key-change-this-in-production-min-32-characters-long",
        "Email__Sandbox__Username": "your-mailtrap-username",
        "Email__Sandbox__Password": "your-mailtrap-password"
      }
    }
  }
}
```

Затем просто нажмите F5 в Visual Studio.

---

## 🐛 Troubleshooting

### Переменные не загружаются

**Проблема:** Приложение не видит переменные из .env

**Решение:**

1. **Проверьте, что переменные установлены:**

```powershell
# Windows PowerShell
[Environment]::GetEnvironmentVariable("Jwt__SecretKey")

# Linux/Mac
echo $Jwt__SecretKey
```

2. **Убедитесь, что запускаете в той же сессии:**

```powershell
# Windows - всё в одной сессии PowerShell
.\load-env.ps1
cd src/TaskMind.API
dotnet run

# Linux/Mac - используйте source
source load-env.sh
cd src/TaskMind.API
dotnet run
```

3. **Альтернатива - используйте User Secrets:**

```bash
cd src/TaskMind.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres"
dotnet user-secrets set "Jwt:SecretKey" "your-secret-key"
```

### Ошибка подключения к БД

**Симптом:** `Connection refused` или `timeout`

**Решение:**

1. Убедитесь, что PostgreSQL запущен:

```bash
# Windows
Get-Service -Name postgresql*

# Linux
sudo systemctl status postgresql

# Mac
brew services list | grep postgresql
```

2. Проверьте строку подключения в .env:

```env
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=your_password
```

3. Создайте базу данных если не существует:

```bash
psql -U postgres
CREATE DATABASE task_mind;
\q
```

### Миграции не применяются

**Проблема:** `No pending migrations`

**Решение:**

```bash
cd src/TaskMind.API

# Проверить список миграций
dotnet ef migrations list --project ../TaskMind.Infrastructure

# Применить миграции
dotnet ef database update --project ../TaskMind.Infrastructure

# Если нужно пересоздать БД
dotnet ef database drop --project ../TaskMind.Infrastructure
dotnet ef database update --project ../TaskMind.Infrastructure
```

---

## 🔐 Безопасность

### Важно для production:

1. **Никогда не коммитьте .env в git:**

```bash
# Убедитесь, что .env в .gitignore
echo ".env" >> .gitignore
```

2. **Используйте сильные ключи:**

```powershell
# Windows PowerShell
$bytes = [System.Security.Cryptography.RandomNumberGenerator]::GetBytes(64)
[Convert]::ToBase64String($bytes)

# Linux/Mac
openssl rand -base64 64
```

3. **Разные .env для разных окружений:**

```
.env.development  # Для локальной разработки
.env.staging      # Для staging
.env.production   # Для production (НЕ в git!)
```

---

## 📚 Альтернативные способы конфигурации

### 1. User Secrets (рекомендуется для разработки)

```bash
cd src/TaskMind.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..."
dotnet user-secrets set "Jwt:SecretKey" "..."
```

**Преимущества:**
- Безопасно (не в проекте)
- Автоматически загружается
- Не нужны скрипты

### 2. appsettings.Development.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;..."
  },
  "Jwt": {
    "SecretKey": "your-secret-key"
  }
}
```

**Недостатки:**
- Может попасть в git
- Нужно добавить в .gitignore

### 3. Переменные окружения системы

```powershell
# Windows - установить на уровне пользователя
[Environment]::SetEnvironmentVariable("Jwt__SecretKey", "value", "User")

# Linux/Mac - добавить в ~/.bashrc или ~/.zshrc
export Jwt__SecretKey="value"
```

---

## ✅ Checklist перед запуском

- [ ] PostgreSQL установлен и запущен
- [ ] База данных `task_mind` создана
- [ ] Файл `.env` создан и настроен
- [ ] `.env` добавлен в `.gitignore`
- [ ] Переменные окружения загружены (через скрипт)
- [ ] Миграции применены
- [ ] Можно запускать `dotnet run`

---

**Готово!** Теперь вы можете запустить проект локально через .env файл! 🚀

Если что-то не работает, проверьте:
1. Логи приложения
2. Что переменные установлены: `echo $Jwt__SecretKey`
3. Что PostgreSQL доступна: `psql -U postgres -d task_mind`
