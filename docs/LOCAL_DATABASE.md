# Локальная база данных (Windows / Docker)

Из корня backend:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/migrate-local.ps1
```

Требуется запущенный Docker Desktop. Скрипт объединяет конфигурацию API из
`D:\free-folder\docker-compose.yml` и `.env` с локальным `docker-compose.yml`.
Для другой папки передайте `-ConfigDirectory 'D:\path'`.
Локальный compose-файл используется как дополнение, а не самостоятельно.

Скрипт запускает PostgreSQL, применяет миграции исходного проекта через
.NET SDK в одноразовом контейнере и запускает существующий образ API
с подключением к локальной базе. При ошибке миграции запуск API прерывается.
Первый запуск требует интернета для загрузки образов и NuGet-пакетов.
Повторный запуск применяет только новые миграции.

## Подключение с компьютера

- Host: `localhost`
- Port: `5433`
- Database: `taskmind`
- User: `taskmind`
- Password: `taskmind_local`

```text
Host=localhost;Port=5433;Database=taskmind;Username=taskmind;Password=taskmind_local
```

Внутри Docker API использует `postgres:5432`.
Данные сохраняются в Docker volume `free-folder_postgres-data`.
Это новая локальная база со схемой и начальными категориями;
перенос пользовательских данных с удалённого сервера не выполняется.

## Проверка

- Swagger: http://localhost:5062/swagger
- Health: http://localhost:5062/health

```powershell
'SELECT * FROM "__EFMigrationsHistory";' | docker exec -i taskmind-postgres psql -U taskmind -d taskmind
```

Миграция `SyncCurrentModel` фиксирует начальные категории в snapshot EF.
Первоначальная миграция уже добавляет их с другими ID, поэтому новые записи
вставляются только при отсутствии соответствующего имени.
