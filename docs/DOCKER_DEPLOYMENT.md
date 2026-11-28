# TaskMind Docker Deployment Guide

## 🐳 Быстрый старт с Docker

### Предварительные требования

- Docker 20.10+
- Docker Compose 2.0+
- PostgreSQL (может быть внешним или в отдельном контейнере)

---

## 📋 Настройка окружения

### 1. Создать .env файл

```bash
cp .env.example .env
```

### 2. Отредактировать .env

Минимальная конфигурация:

```bash
# Database Configuration
DATABASE_URL=Host=your-postgres-host;Port=5432;Database=task_mind;Username=postgres;Password=your_password

# JWT Configuration (обязательно изменить!)
JWT_SECRET_KEY=your-super-secret-key-min-32-characters-change-this-in-production

# AI Configuration
AI_PROVIDER=mock  # или "gemini" для использования Google Gemini API
AI_GEMINI_API_KEY=  # заполнить только если AI_PROVIDER=gemini
```

---

## 🚀 Запуск

### С mock AI-провайдером (по умолчанию, без внешних API)

```bash
# Сборка и запуск
docker-compose up -d

# Проверка логов
docker-compose logs -f api

# Проверка здоровья
curl http://localhost:5062/health
```

### С Google Gemini API

```bash
# 1. Получить API-ключ: https://ai.google.dev/

# 2. Отредактировать .env
nano .env
# Установить:
# AI_PROVIDER=gemini
# AI_GEMINI_API_KEY=your-gemini-api-key

# 3. Запустить
docker-compose up -d
```

---

## 🔧 Конфигурация AI в Docker

### Переменные окружения в docker-compose.yml

```yaml
environment:
  # AI Configuration
  AI__Provider: ${AI_PROVIDER:-mock}
  AI__Gemini__ApiKey: ${AI_GEMINI_API_KEY:-}
  AI__Gemini__Model: ${AI_GEMINI_MODEL:-gemini-4-hydrogen}
  AI__Gemini__Temperature: ${AI_GEMINI_TEMPERATURE:-0.3}
  AI__Gemini__MaxOutputTokens: ${AI_GEMINI_MAX_OUTPUT_TOKENS:-2048}
  AI__Gemini__TimeoutSeconds: ${AI_GEMINI_TIMEOUT_SECONDS:-30}
```

### Параметры в .env

```bash
# AI Provider: "mock" или "gemini"
AI_PROVIDER=mock

# Gemini API Configuration (только если AI_PROVIDER=gemini)
AI_GEMINI_API_KEY=AIzaSy...  # Ваш ключ от Google
AI_GEMINI_MODEL=gemini-4-hydrogen
AI_GEMINI_TEMPERATURE=0.3
AI_GEMINI_MAX_OUTPUT_TOKENS=2048
AI_GEMINI_TIMEOUT_SECONDS=30
```

---

## 🔄 Переключение между mock и Gemini

### Метод 1: Редактирование .env

```bash
# Переключиться на Gemini
nano .env
# Изменить: AI_PROVIDER=gemini
# Добавить: AI_GEMINI_API_KEY=your-key

# Перезапустить контейнер
docker-compose restart api
```

### Метод 2: Переменные окружения при запуске

```bash
# Запуск с Gemini
AI_PROVIDER=gemini AI_GEMINI_API_KEY=your-key docker-compose up -d

# Запуск с mock
AI_PROVIDER=mock docker-compose up -d
```

---

## 📊 Проверка конфигурации

### 1. Проверить логи при старте

```bash
docker-compose logs api | grep -i "ai"
```

**Ожидаемый вывод с mock:**
```
info: TaskMind.Infrastructure.DependencyInjection[0]
      AI Provider: mock
info: TaskMind.Infrastructure.AI.MockAiClient[0]
      Mock AI client initialized
```

**Ожидаемый вывод с Gemini:**
```
info: TaskMind.Infrastructure.DependencyInjection[0]
      AI Provider: gemini
info: TaskMind.Infrastructure.AI.GeminiAiClient[0]
      Gemini AI client initialized with model: gemini-4-hydrogen
```

### 2. Проверить через API

```bash
# Получить токен
TOKEN=$(curl -X POST http://localhost:5062/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}' \
  | jq -r '.accessToken')

# Получить план
PLAN=$(curl -X GET "http://localhost:5062/api/v1/planner/day?timeZone=Europe/Kyiv" \
  -H "Authorization: Bearer $TOKEN")

VERSION=$(echo $PLAN | jq -r '.planVersion')

# Запросить AI
curl -X POST http://localhost:5062/api/v1/planner/assistant \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"timeZone\": \"Europe/Kyiv\",
    \"planVersion\": \"$VERSION\",
    \"mode\": \"analyze\"
  }" | jq '.insights[].message'
```

**С mock:** "This is a mock response..."  
**С Gemini:** Реальный AI-ответ

---

## 🗄️ Настройка с PostgreSQL в Docker

### docker-compose.yml с БД

```yaml
version: '3.8'

services:
  postgres:
    image: postgres:16-alpine
    container_name: taskmind-postgres
    restart: unless-stopped
    environment:
      POSTGRES_DB: task_mind
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: ${DB_PASSWORD}
    volumes:
      - postgres-data:/var/lib/postgresql/data
    networks:
      - taskmind-network
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 10s
      timeout: 5s
      retries: 5

  api:
    image: fairkill07/taskmind-api:latest
    build:
      context: .
      dockerfile: Dockerfile
    container_name: taskmind-api
    restart: unless-stopped
    depends_on:
      postgres:
        condition: service_healthy
    environment:
      ConnectionStrings__DefaultConnection: "Host=postgres;Port=5432;Database=task_mind;Username=postgres;Password=${DB_PASSWORD}"
      AI__Provider: ${AI_PROVIDER:-mock}
      AI__Gemini__ApiKey: ${AI_GEMINI_API_KEY:-}
      # ... остальные переменные
    ports:
      - "5062:5062"
    networks:
      - taskmind-network

volumes:
  postgres-data:

networks:
  taskmind-network:
    driver: bridge
```

### .env для полной конфигурации

```bash
# Database
DB_PASSWORD=secure_password_here

# AI Configuration
AI_PROVIDER=gemini
AI_GEMINI_API_KEY=AIzaSy...

# JWT (обязательно изменить!)
JWT_SECRET_KEY=your-super-secret-key-min-32-characters-long
```

---

## 🔐 Безопасность

### ✅ Правильно:

```bash
# .env файл с секретами (добавлен в .gitignore)
AI_GEMINI_API_KEY=AIzaSy...
JWT_SECRET_KEY=...

# docker-compose.yml ссылается на переменные
AI__Gemini__ApiKey: ${AI_GEMINI_API_KEY}
```

### ❌ Неправильно:

```yaml
# НЕ хардкодите ключи в docker-compose.yml!
environment:
  AI__Gemini__ApiKey: "AIzaSy..."  # ❌ Плохо
```

---

## 📝 Примеры .env

### Для разработки (mock)

```bash
# Database
DATABASE_URL=Host=localhost;Port=5432;Database=task_mind;Username=postgres;Password=postgres

# JWT
JWT_SECRET_KEY=dev-secret-key-change-in-production-min-32-chars

# AI - mock provider (no external API calls)
AI_PROVIDER=mock

# Email (optional for dev)
EMAIL_USE_SANDBOX=true
EMAIL_SANDBOX_USERNAME=
EMAIL_SANDBOX_PASSWORD=
```

### Для staging (Gemini)

```bash
# Database
DATABASE_URL=Host=staging-db.example.com;Port=5432;Database=task_mind;Username=postgres;Password=secure_password

# JWT
JWT_SECRET_KEY=staging-secret-key-must-be-at-least-32-characters-long

# AI - Gemini provider
AI_PROVIDER=gemini
AI_GEMINI_API_KEY=AIzaSyBbkV...  # Staging API key
AI_GEMINI_MODEL=gemini-4-hydrogen
AI_GEMINI_TEMPERATURE=0.3

# Email
EMAIL_USE_SANDBOX=true
EMAIL_SANDBOX_USERNAME=staging_username
EMAIL_SANDBOX_PASSWORD=staging_password
```

### Для production (Gemini + all features)

```bash
# Database (Azure PostgreSQL)
DATABASE_URL=Host=prod-db.postgres.database.azure.com;Port=5432;Database=task_mind;Username=admin@prod-db;Password=secure_password;SslMode=Require

# JWT (хранить в Azure Key Vault или AWS Secrets Manager)
JWT_SECRET_KEY=${KEY_VAULT_JWT_SECRET}

# AI - Gemini provider (ключ из secrets manager)
AI_PROVIDER=gemini
AI_GEMINI_API_KEY=${KEY_VAULT_GEMINI_API_KEY}
AI_GEMINI_MODEL=gemini-1.5-pro  # Pro для production
AI_GEMINI_TEMPERATURE=0.2
AI_GEMINI_MAX_OUTPUT_TOKENS=4096

# Email (Mailtrap Production)
EMAIL_USE_SANDBOX=false
EMAIL_PROD_USERNAME=api
EMAIL_PROD_API_TOKEN=${KEY_VAULT_EMAIL_TOKEN}

# URLs
APP_FRONTEND_URL=https://taskmind.example.com
APP_BACKEND_URL=https://api.taskmind.example.com

# CORS
CORS_ORIGIN_1=https://taskmind.example.com
CORS_ORIGIN_2=https://www.taskmind.example.com

# Settings
ASPNETCORE_ENVIRONMENT=Production
USE_HTTPS_REDIRECTION=true
```

---

## 🔄 Обновление и миграции

### Применение миграций при старте

Добавить в docker-compose.yml:

```yaml
api:
  # ... существующая конфигурация
  command: >
    sh -c "
      dotnet ef database update --project /app/TaskMind.Infrastructure.dll &&
      dotnet TaskMind.API.dll
    "
```

Или создать entrypoint.sh:

```bash
#!/bin/sh
echo "Applying migrations..."
dotnet ef database update --project /app/TaskMind.Infrastructure.dll

echo "Starting API..."
exec dotnet TaskMind.API.dll
```

---

## 🐛 Troubleshooting

### Проблема: AI returns 503 ai_unavailable

**Причина:** Провайдер "gemini" выбран, но ключ пустой или неверный.

**Решение:**
```bash
# Проверить переменные
docker-compose exec api env | grep AI

# Должно быть:
AI__Provider=gemini
AI__Gemini__ApiKey=AIzaSy...

# Если пусто, исправить .env и перезапустить
docker-compose restart api
```

### Проблема: Контейнер не подхватывает изменения .env

**Причина:** Docker Compose кеширует переменные.

**Решение:**
```bash
# Пересоздать контейнеры
docker-compose down
docker-compose up -d
```

### Проблема: Permission denied для .env

**Причина:** Неправильные права доступа.

**Решение:**
```bash
chmod 600 .env
```

### Проблема: Gemini rate limit (429)

**Причина:** Превышен лимит Google API.

**Решение:**
```bash
# Переключиться на mock
docker-compose down
AI_PROVIDER=mock docker-compose up -d

# Или подождать и использовать Gemini Pro
```

---

## 📊 Мониторинг

### Healthcheck endpoint

```bash
# Проверка здоровья API
curl http://localhost:5062/health
```

### Логи в реальном времени

```bash
# Все логи
docker-compose logs -f

# Только API
docker-compose logs -f api

# AI-related логи
docker-compose logs -f api | grep -i "ai\|gemini\|mock"
```

### Метрики AI-использования

```bash
# Количество AI-запросов в логах
docker-compose logs api | grep "Planner assistant completed" | wc -l

# Последние AI-запросы
docker-compose logs api --tail=100 | grep "Planner assistant"
```

---

## 🚀 Production Deployment

### Docker Swarm

```bash
# Инициализация swarm
docker swarm init

# Создать секреты
echo "your-gemini-key" | docker secret create gemini_api_key -
echo "your-jwt-secret" | docker secret create jwt_secret_key -

# Деплой
docker stack deploy -c docker-compose.prod.yml taskmind
```

### Kubernetes

См. `docs/AI_CONFIGURATION.md` раздел "Kubernetes".

---

## 📚 Дополнительные ресурсы

- **AI Configuration:** `docs/AI_CONFIGURATION.md`
- **API Examples:** `docs/PLANNER_API_EXAMPLES.md`
- **Testing Guide:** `docs/PLANNER_TESTING_GUIDE.md`
- **Main README:** `README.md`

---

**Версия:** 1.0  
**Дата:** 2026-11-28  
**Статус:** ✅ Complete
