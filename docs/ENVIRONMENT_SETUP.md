# Настройка переменных окружения

## Обзор

Для безопасного хранения конфиденциальных данных (credentials, API keys, connection strings) используйте переменные окружения вместо hardcoded значений в `appsettings.json`.

## Быстрый старт

### 1. Создайте .env файл

Скопируйте `.env.example` в `.env`:

```bash
cp .env.example .env
```

### 2. Заполните значения

Отредактируйте `.env` файл, добавив реальные credentials:

```env
DATABASE_URL=User ID=postgres;Password=your_real_password;Host=localhost;Port=5432;Database=task_mind
EMAIL_SANDBOX_USERNAME=your_mailtrap_username
EMAIL_SANDBOX_PASSWORD=your_mailtrap_password
JWT_SECRET_KEY=generate-a-strong-random-key-min-32-chars
```

### 3. Загрузите переменные

#### Для Development (Visual Studio / Rider):

Используйте **User Secrets**:

```bash
cd src/TaskMind.API

# Инициализация User Secrets
dotnet user-secrets init

# Добавление секретов
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=your_password"
dotnet user-secrets set "Jwt:SecretKey" "your-super-secret-key-min-32-chars"
dotnet user-secrets set "Email:Sandbox:Username" "your_mailtrap_username"
dotnet user-secrets set "Email:Sandbox:Password" "your_mailtrap_password"
```

#### Для Production (Docker / Linux):

Используйте environment variables:

```bash
export DB_PASSWORD="your_password"
export JWT_SECRET_KEY="your-secret-key"
export MAILTRAP_API_TOKEN="your_api_token"
```

Или в Docker Compose:

```yaml
version: '3.8'
services:
  api:
    image: taskmind-api
    environment:
      - ConnectionStrings__DefaultConnection=Host=db;Port=5432;Database=task_mind;Username=postgres;Password=${DB_PASSWORD}
      - Jwt__SecretKey=${JWT_SECRET_KEY}
      - Email__Production__ApiToken=${MAILTRAP_API_TOKEN}
    env_file:
      - .env
```

## Приоритет конфигурации

.NET загружает конфигурацию в следующем порядке (последний имеет приоритет):

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. User Secrets (только Development)
4. Environment Variables
5. Command-line arguments

## Рекомендации по безопасности

### ✅ DO:

- Используйте User Secrets для локальной разработки
- Используйте переменные окружения на серверах
- Храните `.env` в `.gitignore`
- Генерируйте сильные случайные ключи для JWT
- Регулярно ротируйте API токены
- Используйте разные credentials для dev/staging/prod

### ❌ DON'T:

- Никогда не коммитьте `.env` в Git
- Не храните production secrets в `appsettings.json`
- Не используйте слабые или тестовые пароли в production
- Не используйте одни и те же credentials для всех сред

## Генерация секретных ключей

### JWT Secret Key (минимум 32 символа):

```bash
# Linux/Mac
openssl rand -base64 32

# PowerShell
[Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Minimum 0 -Maximum 256 }))
```

### Secure Random Password:

```bash
# Linux/Mac
openssl rand -base64 24

# PowerShell
Add-Type -AssemblyName System.Web
[System.Web.Security.Membership]::GeneratePassword(24, 8)
```

## Проверка конфигурации

Запустите health check для проверки подключения к БД:

```bash
curl http://localhost:5062/api/v1/health
curl http://localhost:5062/api/v1/health/db
```

## Troubleshooting

### Ошибка: "JWT SecretKey is not configured"

Убедитесь, что `Jwt:SecretKey` установлен в:
- `appsettings.json` (для dev)
- User Secrets (рекомендуется для dev)
- Environment variables (для production)

### Ошибка: "Cannot connect to database"

Проверьте:
1. PostgreSQL запущен: `pg_isready`
2. Connection string корректен
3. Firewall правила позволяют подключение
4. Credentials верны

### Письма не отправляются

Проверьте:
1. Email credentials в User Secrets или env variables
2. Mailtrap Sandbox/Production credentials
3. Логи приложения: `dotnet run --project src/TaskMind.API`

## Примеры для разных сред

### Development (User Secrets)

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_mind_dev;Username=postgres;Password=dev_password"
dotnet user-secrets set "Email:UseSandbox" "true"
```

### Staging (Environment Variables)

```bash
export ASPNETCORE_ENVIRONMENT=Staging
export ConnectionStrings__DefaultConnection="Host=staging-db;Port=5432;Database=task_mind_staging;Username=app_user;Password=staging_pass"
export Email__UseSandbox="true"
```

### Production (Environment Variables)

```bash
export ASPNETCORE_ENVIRONMENT=Production
export ConnectionStrings__DefaultConnection="Host=prod-db;Port=5432;Database=task_mind;Username=app_user;Password=strong_prod_pass"
export Email__UseSandbox="false"
export Email__Production__ApiToken="your_production_token"
export Jwt__SecretKey="ultra-secure-production-key-64-chars-long"
```

## Дополнительные ресурсы

- [ASP.NET Core Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/)
- [Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [Environment Variables in Docker](https://docs.docker.com/compose/environment-variables/)
- [Mailtrap Documentation](https://help.mailtrap.io/article/109-getting-started-with-mailtrap-email-api)
