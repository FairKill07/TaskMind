# 🐳 Docker Deployment Guide

Это руководство поможет развернуть TaskMind API в Docker с подключением к существующей базе данных.

---

## 📋 Предварительные требования

- Docker Engine 20.10+
- Docker Compose 2.0+
- Существующая PostgreSQL база данных (14+)

---

## 🚀 Быстрый старт

### 1. Подготовка окружения

**Важно:** API **НЕ создает** базу данных автоматически. У вас должна быть готовая PostgreSQL база данных.

Скопируйте файл с переменными окружения:

```bash
cp .env.docker .env
```

### 2. Настройка .env файла

Отредактируйте `.env` и установите свои значения:

```env
# Подключение к вашей базе данных
DATABASE_URL=User ID=postgres;Password=your_password;Host=192.168.0.113;Port=5432;Database=task_mind

# JWT секретный ключ (минимум 32 символа!)
JWT_SECRET_KEY=your-super-secret-key-change-this-in-production-min-32-characters-long

# Email настройки (Mailtrap для тестирования)
EMAIL_SANDBOX_USERNAME=your-mailtrap-username
EMAIL_SANDBOX_PASSWORD=your-mailtrap-password
```

**Важные параметры:**

| Параметр | Описание | Обязательный |
|----------|----------|--------------|
| `DATABASE_URL` | Строка подключения к PostgreSQL | ✅ Да |
| `JWT_SECRET_KEY` | Секретный ключ для JWT (мин 32 символа) | ✅ Да |
| `EMAIL_SANDBOX_USERNAME` | Mailtrap username для email | ✅ Да |
| `EMAIL_SANDBOX_PASSWORD` | Mailtrap password | ✅ Да |

### 3. Применение миграций базы данных

**Перед первым запуском** примените миграции к вашей базе данных:

```bash
# Локально (если у вас установлен .NET SDK)
cd src/TaskMind.API
dotnet ef database update --project ../TaskMind.Infrastructure

# ИЛИ через Docker (после первого запуска контейнера)
docker-compose exec api dotnet ef database update
```

### 4. Запуск контейнера

```bash
# Сборка и запуск
docker-compose up -d

# Просмотр логов
docker-compose logs -f api
```

API будет доступен по адресу:
- **Swagger UI**: http://localhost:5062/swagger
- **Health Check**: http://localhost:5062/health

---

## ⚙️ Конфигурация

### Изменение порта API

Отредактируйте `.env`:

```env
API_PORT=8080        # API будет доступен на порту 8080
```

Или укажите при запуске:

```bash
API_PORT=8080 docker-compose up -d
```

### Подключение к базе данных

#### Формат строки подключения:

```env
DATABASE_URL=User ID=username;Password=password;Host=hostname;Port=5432;Database=dbname
```

#### Примеры:

**Локальная PostgreSQL:**
```env
DATABASE_URL=User ID=postgres;Password=postgres;Host=host.docker.internal;Port=5432;Database=task_mind
```

**Удаленная БД:**
```env
DATABASE_URL=User ID=myuser;Password=securepass;Host=192.168.1.100;Port=5432;Database=task_mind
```

**PostgreSQL в Docker сети:**
```env
DATABASE_URL=User ID=postgres;Password=postgres;Host=postgres_container;Port=5432;Database=task_mind
```

**Важно:** Если БД на том же хосте, используйте:
- Windows/Mac: `host.docker.internal`
- Linux: IP адрес хоста или добавьте `--network="host"` в docker-compose

### CORS настройка

Для работы с несколькими фронтендами отредактируйте `.env`:

```env
CORS_ORIGIN_1=http://localhost:3000
CORS_ORIGIN_2=https://app.taskmind.com
CORS_ORIGIN_3=https://admin.taskmind.com
```

Для разрешения всех origins (только development!):

```env
CORS_ORIGIN_1=*
```

### Email конфигурация

**Development (Mailtrap):**
```env
EMAIL_USE_SANDBOX=true
EMAIL_SANDBOX_USERNAME=your-username
EMAIL_SANDBOX_PASSWORD=your-password
```

**Production:**
```env
EMAIL_USE_SANDBOX=false
EMAIL_FROM=noreply@yourdomain.com
EMAIL_PROD_HOST=smtp.gmail.com
EMAIL_PROD_PORT=587
EMAIL_PROD_USERNAME=your-email@gmail.com
EMAIL_PROD_API_TOKEN=your-app-password
```

---

## 🔧 Управление

### Остановка и запуск

```bash
# Остановка
docker-compose stop

# Запуск
docker-compose start

# Перезапуск
docker-compose restart api
```

### Удаление контейнера

```bash
# Остановка и удаление контейнера
docker-compose down

# Полная очистка (включая образы)
docker-compose down --rmi all
```

### Просмотр логов

```bash
# Все логи в реальном времени
docker-compose logs -f api

# Последние 100 строк
docker-compose logs --tail=100 api

# Логи с временными метками
docker-compose logs -f -t api
```

### Обновление после изменения кода

```bash
# Пересборка образа
docker-compose build api

# Пересборка и перезапуск
docker-compose up -d --build api

# Без кэша (полная пересборка)
docker-compose build --no-cache api
```

---

## 🗄️ Работа с базой данных

### Применение миграций

```bash
# Через запущенный контейнер
docker-compose exec api dotnet ef database update

# Создание новой миграции (локально)
cd src/TaskMind.API
dotnet ef migrations add MigrationName --project ../TaskMind.Infrastructure
```

### Откат миграции

```bash
docker-compose exec api dotnet ef database update PreviousMigrationName
```

### Проверка состояния миграций

```bash
docker-compose exec api dotnet ef migrations list
```

### Seed данных

После применения миграций автоматически создаются:
- 8 предустановленных категорий
- Начальная структура таблиц

---

## 🔍 Troubleshooting

### API не запускается

1. **Проверьте логи:**
```bash
docker-compose logs api
```

2. **Проверьте подключение к БД:**
```bash
# Убедитесь, что БД доступна из контейнера
docker-compose exec api ping your_db_host
```

3. **Проверьте переменные окружения:**
```bash
docker-compose config
```

### Ошибка подключения к базе данных

**Симптом:** `Connection refused` или `timeout`

**Решения:**

1. **Проверьте доступность БД:**
```bash
# Если БД на localhost
DATABASE_URL=User ID=postgres;Password=postgres;Host=host.docker.internal;Port=5432;Database=task_mind
```

2. **Для Linux используйте IP хоста:**
```bash
# Узнайте IP
ip addr show docker0

# Используйте в DATABASE_URL
Host=172.17.0.1
```

3. **Если БД в другом Docker контейнере:**
```bash
# Добавьте в одну сеть
docker network connect taskmind-network postgres_container
```

### Порт занят

**Симптом:** `port is already allocated`

**Решение:** Измените порт в `.env`:
```env
API_PORT=8080
```

### Проблемы с миграциями

**Симптом:** `No migrations found`

**Решение:**
```bash
# Убедитесь, что миграции существуют
ls src/TaskMind.Infrastructure/Migrations/

# Примените миграции заново
docker-compose exec api dotnet ef database update
```

---

## 📊 Мониторинг

### Health Checks

API имеет встроенный health check endpoint:

```bash
# Проверка здоровья API
curl http://localhost:5062/health

# Ожидаемый ответ
{"status":"Healthy"}

# Docker health check
docker inspect --format='{{.State.Health.Status}}' taskmind-api
```

### Метрики контейнера

```bash
# Использование ресурсов
docker stats taskmind-api

# Детальная информация
docker inspect taskmind-api
```

---

## 🏗️ Production Deployment

### Рекомендации

1. **Используйте сильные пароли:**
```env
JWT_SECRET_KEY=$(openssl rand -base64 64)
```

2. **Настройте HTTPS через reverse proxy:**
```nginx
server {
    listen 443 ssl;
    server_name api.taskmind.com;
    
    location / {
        proxy_pass http://localhost:5062;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
    }
}
```

3. **Используйте Docker secrets:**
```yaml
services:
  api:
    secrets:
      - db_password
      - jwt_secret
```

4. **Ограничьте доступ:**
```yaml
services:
  api:
    ports:
      - "127.0.0.1:5062:5062"  # Только localhost
```

5. **Настройте логирование:**
```yaml
services:
  api:
    logging:
      driver: "json-file"
      options:
        max-size: "10m"
        max-file: "3"
```

### Production checklist

- [ ] Изменен `JWT_SECRET_KEY` на случайную строку 64+ символа
- [ ] Настроен production email (не sandbox)
- [ ] CORS настроен только для доверенных доменов
- [ ] HTTPS настроен через reverse proxy
- [ ] База данных backup настроен
- [ ] Мониторинг и логирование настроены
- [ ] Health checks работают
- [ ] `.env` файл **НЕ** в git репозитории

---

## 🚀 Примеры использования

### Локальная разработка

```bash
# 1. Настройка
cp .env.docker .env
nano .env

# 2. Запуск
docker-compose up -d

# 3. Применить миграции
docker-compose exec api dotnet ef database update

# 4. Проверка
curl http://localhost:5062/health
```

### Production развертывание

```bash
# 1. Клонировать репозиторий
git clone https://github.com/your-repo/taskmind-api.git
cd taskmind-api

# 2. Настроить .env для production
cp .env.docker .env
nano .env  # Установить production настройки

# 3. Запустить
docker-compose up -d

# 4. Применить миграции
docker-compose exec api dotnet ef database update

# 5. Проверить
docker-compose logs -f api
curl http://localhost:5062/health
```

### Обновление версии

```bash
# 1. Остановить контейнер
docker-compose down

# 2. Обновить код
git pull origin main

# 3. Пересобрать
docker-compose build --no-cache

# 4. Запустить
docker-compose up -d

# 5. Применить новые миграции (если есть)
docker-compose exec api dotnet ef database update
```

---

## 📚 Дополнительные ресурсы

- [Документация PostgreSQL](https://www.postgresql.org/docs/)
- [Docker Documentation](https://docs.docker.com/)
- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet-aspnet/)
- [EF Core Migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/)

---

## 🆘 Поддержка

При возникновении проблем:

1. Проверьте логи: `docker-compose logs api`
2. Проверьте health check: `curl http://localhost:5062/health`
3. Проверьте подключение к БД
4. Проверьте документацию: `/docs`
5. Создайте issue в репозитории

---

**Версия**: 1.0.0  
**Последнее обновление**: 2026-10-15
