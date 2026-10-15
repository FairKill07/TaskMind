# 🐳 Docker Deployment Guide

Это руководство поможет развернуть TaskMind API в Docker контейнере.

---

## 📋 Предварительные требования

- Docker Engine 20.10+
- Docker Compose 2.0+
- Минимум 2GB RAM для контейнеров

---

## 🚀 Быстрый старт

### 1. Подготовка окружения

Скопируйте файл с переменными окружения:

```bash
cp .env.docker .env
```

Отредактируйте `.env` и установите свои значения:
- `DB_PASSWORD` - пароль для PostgreSQL
- `JWT_SECRET_KEY` - секретный ключ для JWT (минимум 32 символа)
- `EMAIL_SANDBOX_USERNAME` и `EMAIL_SANDBOX_PASSWORD` - Mailtrap credentials

### 2. Запуск

```bash
# Сборка и запуск всех сервисов
docker-compose up -d

# Просмотр логов
docker-compose logs -f api

# Проверка статуса
docker-compose ps
```

### 3. Применение миграций

После первого запуска примените миграции базы данных:

```bash
docker-compose exec api dotnet ef database update
```

### 4. Проверка работоспособности

API доступен по адресу:
- **Swagger UI**: http://localhost:5062/swagger
- **Health Check**: http://localhost:5062/health

---

## ⚙️ Конфигурация

### Изменение портов

Отредактируйте `.env`:

```env
API_PORT=8080        # API будет доступен на порту 8080
DB_PORT=5433         # PostgreSQL на порту 5433
```

Или укажите при запуске:

```bash
API_PORT=8080 DB_PORT=5433 docker-compose up -d
```

### CORS настройка

Для production с несколькими доменами:

```env
CORS_ORIGIN_1=https://app.taskmind.com
CORS_ORIGIN_2=https://admin.taskmind.com
CORS_ORIGIN_3=https://mobile.taskmind.com
```

Для разрешения всех origins (не рекомендуется):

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

### Остановка сервисов

```bash
# Остановка
docker-compose stop

# Остановка и удаление контейнеров
docker-compose down

# Остановка + удаление volumes (удалит базу данных!)
docker-compose down -v
```

### Перезапуск

```bash
# Перезапуск одного сервиса
docker-compose restart api

# Перезапуск всех сервисов
docker-compose restart
```

### Просмотр логов

```bash
# Все сервисы
docker-compose logs -f

# Только API
docker-compose logs -f api

# Только база данных
docker-compose logs -f postgres

# Последние 100 строк
docker-compose logs --tail=100 api
```

### Обновление после изменения кода

```bash
# Пересборка образа
docker-compose build api

# Пересборка и запуск
docker-compose up -d --build api
```

---

## 🗄️ Работа с базой данных

### Подключение к PostgreSQL

```bash
# Через docker-compose
docker-compose exec postgres psql -U postgres -d task_mind

# Или через порт на хосте
psql -h localhost -p 5432 -U postgres -d task_mind
```

### Backup базы данных

```bash
# Создать backup
docker-compose exec -T postgres pg_dump -U postgres task_mind > backup_$(date +%Y%m%d_%H%M%S).sql

# Восстановить из backup
docker-compose exec -T postgres psql -U postgres task_mind < backup.sql
```

### Миграции

```bash
# Применить миграции
docker-compose exec api dotnet ef database update

# Откатить миграцию
docker-compose exec api dotnet ef database update PreviousMigrationName

# Создать новую миграцию (в development)
dotnet ef migrations add MigrationName --project src/TaskMind.Infrastructure --startup-project src/TaskMind.API
```

---

## 🔍 Troubleshooting

### API не запускается

1. Проверьте логи:
```bash
docker-compose logs api
```

2. Убедитесь, что база данных готова:
```bash
docker-compose ps
```

3. Проверьте переменные окружения:
```bash
docker-compose config
```

### База данных не доступна

```bash
# Проверка здоровья базы
docker-compose exec postgres pg_isready -U postgres

# Перезапуск базы данных
docker-compose restart postgres
```

### Порты заняты

Измените порты в `.env`:
```env
API_PORT=8080
DB_PORT=5433
```

---

## 🏗️ Production Deployment

### Рекомендации для production

1. **Используйте environment-specific конфигурацию:**

```bash
# Создайте docker-compose.prod.yml
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

2. **Настройте secrets management:**
   - Используйте Docker Secrets или внешний vault (HashiCorp Vault, AWS Secrets Manager)
   - Никогда не коммитьте `.env` файлы с реальными credentials

3. **Настройте reverse proxy:**
   - Nginx или Traefik для HTTPS termination
   - Rate limiting
   - Load balancing

4. **Мониторинг:**
   - Добавьте Prometheus + Grafana
   - Настройте health checks
   - Логирование в централизованную систему (ELK, Loki)

5. **Backup стратегия:**
   - Автоматические backup базы данных
   - Хранение backup в S3 или подобном хранилище

---

## 📊 Мониторинг

### Health Checks

API имеет встроенный health check endpoint:

```bash
# Проверка здоровья API
curl http://localhost:5062/health

# Docker health check
docker inspect --format='{{.State.Health.Status}}' taskmind-api
```

### Метрики Docker

```bash
# Использование ресурсов
docker stats taskmind-api taskmind-db

# Детальная информация
docker inspect taskmind-api
```

---

## 🔐 Безопасность

### Checklist для production:

- [ ] Измените `JWT_SECRET_KEY` на случайную строку минимум 64 символа
- [ ] Используйте сильный пароль для `DB_PASSWORD`
- [ ] Настройте CORS только для доверенных доменов
- [ ] Используйте HTTPS (настройте reverse proxy)
- [ ] Ограничьте доступ к базе данных (не expose порт наружу)
- [ ] Регулярно обновляйте Docker образы
- [ ] Настройте файрволл и security groups
- [ ] Включите логирование и мониторинг
- [ ] Используйте Docker secrets вместо environment variables для чувствительных данных

---

## 📚 Дополнительные команды

### Очистка системы

```bash
# Удалить неиспользуемые образы
docker image prune -a

# Удалить неиспользуемые volumes
docker volume prune

# Полная очистка Docker
docker system prune -a --volumes
```

### Экспорт/импорт образов

```bash
# Экспорт образа
docker save taskmind-api:latest | gzip > taskmind-api.tar.gz

# Импорт образа
docker load < taskmind-api.tar.gz
```

---

## 🆘 Поддержка

При возникновении проблем:

1. Проверьте логи: `docker-compose logs`
2. Проверьте документацию: `/docs`
3. Создайте issue в репозитории

---

**Версия**: 1.0.0  
**Последнее обновление**: 2026-10-15
