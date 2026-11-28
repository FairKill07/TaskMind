# Настройка AI-провайдера (Gemini)

## 🔑 Способы ввода API-ключа

Вы можете настроить Google Gemini API тремя способами (от наиболее безопасного к наименее):

---

## ✅ Способ 1: User Secrets (Рекомендуется для разработки)

**Преимущества:**
- ✅ Ключ не попадает в Git
- ✅ Не нужно редактировать файлы
- ✅ Легко менять между проектами

```bash
cd src/TaskMind.API

# Включить Gemini провайдер
dotnet user-secrets set "AI:Provider" "gemini"

# Добавить API-ключ
dotnet user-secrets set "AI:Gemini:ApiKey" "YOUR_GEMINI_API_KEY_HERE"

# (Опционально) Настроить модель
dotnet user-secrets set "AI:Gemini:Model" "gemini-1.5-flash"

# (Опционально) Настроить температуру
dotnet user-secrets set "AI:Gemini:Temperature" "0.3"
```

**Проверить сохраненные секреты:**
```bash
dotnet user-secrets list
```

**Удалить секрет:**
```bash
dotnet user-secrets remove "AI:Gemini:ApiKey"
```

---

## ✅ Способ 2: Переменные окружения (Рекомендуется для Production)

### Windows (PowerShell)
```powershell
# Временно (до закрытия терминала)
$env:AI__Provider = "gemini"
$env:AI__Gemini__ApiKey = "YOUR_GEMINI_API_KEY_HERE"
dotnet run --project src/TaskMind.API

# Постоянно (для текущего пользователя)
[System.Environment]::SetEnvironmentVariable('AI__Provider', 'gemini', 'User')
[System.Environment]::SetEnvironmentVariable('AI__Gemini__ApiKey', 'YOUR_KEY_HERE', 'User')
```

### Linux/macOS (Bash)
```bash
# Временно
export AI__Provider="gemini"
export AI__Gemini__ApiKey="YOUR_GEMINI_API_KEY_HERE"
dotnet run --project src/TaskMind.API

# Постоянно (добавить в ~/.bashrc или ~/.zshrc)
echo 'export AI__Provider="gemini"' >> ~/.bashrc
echo 'export AI__Gemini__ApiKey="YOUR_KEY_HERE"' >> ~/.bashrc
source ~/.bashrc
```

### Docker
```yaml
# docker-compose.yml
services:
  taskmind-api:
    image: taskmind-api
    environment:
      - AI__Provider=gemini
      - AI__Gemini__ApiKey=${GEMINI_API_KEY}
    env_file:
      - .env
```

```bash
# .env файл (добавить в .gitignore!)
GEMINI_API_KEY=your-api-key-here
```

---

## ⚠️ Способ 3: appsettings.json (НЕ рекомендуется)

**Используйте только для локального тестирования!**

```json
{
  "AI": {
    "Provider": "gemini",
    "Gemini": {
      "ApiKey": "YOUR_GEMINI_API_KEY_HERE",
      "Model": "gemini-4-hydrogen",
      "Temperature": 0.3,
      "MaxOutputTokens": 2048,
      "TimeoutSeconds": 30
    }
  }
}
```

**⚠️ ВАЖНО:**
- Никогда не коммитьте API-ключи в Git
- Добавьте `appsettings.Development.json` в `.gitignore`
- Используйте этот способ только для тестирования

---

## 🔐 Как получить Gemini API-ключ

1. Перейдите на https://ai.google.dev/
2. Нажмите **"Get API Key"** или **"Get started"**
3. Войдите с Google-аккаунтом
4. Нажмите **"Get API key"** → **"Create API key"**
5. Выберите проект или создайте новый
6. Скопируйте сгенерированный ключ

**Формат ключа:** `AIzaSy...` (39 символов)

**Лимиты бесплатного плана:**
- 15 запросов в минуту
- 1500 запросов в день
- 1 миллион токенов в месяц

---

## ✅ Проверка конфигурации

### Проверка 1: Запуск с mock-провайдером (по умолчанию)

```bash
cd src/TaskMind.API
dotnet run

# В логах должно быть:
# "AI Provider: mock"
```

### Проверка 2: Переключение на Gemini

```bash
# Настроить через user-secrets
dotnet user-secrets set "AI:Provider" "gemini"
dotnet user-secrets set "AI:Gemini:ApiKey" "YOUR_KEY"

# Запустить
dotnet run

# В логах должно быть:
# "AI Provider: gemini"
# "AI Model: gemini-4-hydrogen"
```

### Проверка 3: Тестовый запрос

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

# Проверить AI
curl -X POST http://localhost:5062/api/v1/planner/assistant \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"timeZone\": \"Europe/Kyiv\",
    \"planVersion\": \"$VERSION\",
    \"mode\": \"analyze\"
  }"
```

**Ожидаемый результат с Gemini:**
- Статус: 200 OK
- `outcome`: "analysis"
- `insights`: реальный AI-ответ (не "mock response")

**Если ошибка 503 ai_unavailable:**
- Проверьте правильность API-ключа
- Убедитесь, что `AI:Provider` = "gemini"
- Проверьте логи на наличие ошибок Gemini

---

## 🔄 Переключение между mock и Gemini

### Вернуться на mock (без внешних запросов)
```bash
dotnet user-secrets set "AI:Provider" "mock"
# или
dotnet user-secrets remove "AI:Provider"
```

### Включить Gemini
```bash
dotnet user-secrets set "AI:Provider" "gemini"
```

---

## 📊 Настройки Gemini

### Доступные параметры

| Параметр | Описание | По умолчанию | Диапазон |
|----------|----------|--------------|----------|
| `ApiKey` | API-ключ от Google | (обязательно) | — |
| `Model` | Модель Gemini | `gemini-4-hydrogen` | см. ниже |
| `Temperature` | Креативность ответов | `0.3` | 0.0 - 2.0 |
| `MaxOutputTokens` | Макс. длина ответа | `2048` | 1 - 8192 |
| `TimeoutSeconds` | Таймаут запроса | `30` | 5 - 120 |

### Доступные модели (ноябрь 2026)

⚠️ **ВАЖНО:** Модели Gemini 1.5 были отключены 29 сентября 2025 года!

```bash
# Gemini 4 Hydrogen (рекомендуется для TaskMind Planner)
# Быстрая, доступна на free tier, отлично подходит для планировщика
dotnet user-secrets set "AI:Gemini:Model" "gemini-4-hydrogen"

# Gemini 3.8 Flash (стабильная, проверенная)
dotnet user-secrets set "AI:Gemini:Model" "gemini-3.8-flash"

# Gemini 4 Carbon (для сложных задач)
# Больше возможностей, выше стоимость
dotnet user-secrets set "AI:Gemini:Model" "gemini-4-carbon"

# Gemini 4 Argon (для продвинутого кодинга)
dotnet user-secrets set "AI:Gemini:Model" "gemini-4-argon"

# Gemini 3.5 Flash-Lite (быстрая, легкая)
dotnet user-secrets set "AI:Gemini:Model" "gemini-3.5-flash-lite"
```

**Статус моделей на 28 ноября 2026:**
- ❌ `gemini-1.5-flash` — shut down (29 сентября 2025)
- ❌ `gemini-1.5-pro` — shut down (29 сентября 2025)
- ⚠️ `gemini-2.5-pro` — deprecated, с 1 декабря → `gemini-3.8-flash`
- ⚠️ `gemini-2.5-flash` — deprecated, с 1 декабря → `gemini-3.5-flash-lite`
- ✅ `gemini-4-hydrogen` — GA (12 ноября 2026)
- ✅ `gemini-4-carbon` — GA (10 ноября 2026)
- ✅ `gemini-4-argon` — GA (13 октября 2026)
- ✅ `gemini-3.8-flash` — активна
- ✅ `gemini-3.5-flash-lite` — активна

### Temperature

```bash
# Более детерминированные ответы (рекомендуется для планировщика)
dotnet user-secrets set "AI:Gemini:Temperature" "0.1"

# Баланс (по умолчанию)
dotnet user-secrets set "AI:Gemini:Temperature" "0.3"

# Более креативные ответы
dotnet user-secrets set "AI:Gemini:Temperature" "0.7"
```

---

## 🐛 Решение проблем

### Ошибка: "The Gemini API key is not configured"

**Причина:** Провайдер "gemini" выбран, но ключ не установлен.

**Решение:**
```bash
# Проверить текущие секреты
dotnet user-secrets list

# Добавить ключ
dotnet user-secrets set "AI:Gemini:ApiKey" "YOUR_KEY"
```

### Ошибка: 401 Unauthorized от Gemini

**Причина:** Неверный API-ключ или он был отозван.

**Решение:**
1. Проверьте ключ на https://ai.google.dev/
2. Создайте новый ключ
3. Обновите конфигурацию

### Ошибка: 429 Rate Limited от Gemini

**Причина:** Превышен лимит Google (15 запросов/мин).

**Решение:**
- Подождите 60 секунд
- Или используйте mock-провайдер для разработки
- Или оформите платную подписку

### Ошибка: 504 Gateway Timeout

**Причина:** Gemini не ответил за 30 секунд.

**Решение:**
```bash
# Увеличить таймаут
dotnet user-secrets set "AI:Gemini:TimeoutSeconds" "60"
```

### Провайдер не переключается

**Проверьте приоритет конфигурации:**
1. User Secrets (наивысший)
2. Environment Variables
3. appsettings.json (низший)

```bash
# Убедитесь, что user-secrets не переопределяет
dotnet user-secrets list

# Удалить конфликтующие секреты
dotnet user-secrets remove "AI:Provider"
```

---

## 🔒 Безопасность

### ✅ Правильно:
- Использовать User Secrets для разработки
- Использовать переменные окружения для production
- Хранить ключи в Azure Key Vault / AWS Secrets Manager
- Добавить `appsettings.*.json` в `.gitignore`

### ❌ Неправильно:
- Коммитить API-ключи в Git
- Хранить ключи в коде
- Передавать ключи в query-параметрах
- Логировать API-ключи

---

## 📝 Production Deployment

### Azure App Service
```bash
# Через Azure CLI
az webapp config appsettings set \
  --resource-group myResourceGroup \
  --name myAppName \
  --settings AI__Provider=gemini AI__Gemini__ApiKey=YOUR_KEY
```

### Docker
```bash
# Запуск с переменными окружения
docker run -d \
  -e AI__Provider=gemini \
  -e AI__Gemini__ApiKey=YOUR_KEY \
  taskmind-api
```

### Kubernetes
```yaml
apiVersion: v1
kind: Secret
metadata:
  name: taskmind-secrets
type: Opaque
stringData:
  gemini-api-key: YOUR_KEY
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: taskmind-api
spec:
  template:
    spec:
      containers:
      - name: api
        env:
        - name: AI__Provider
          value: "gemini"
        - name: AI__Gemini__ApiKey
          valueFrom:
            secretKeyRef:
              name: taskmind-secrets
              key: gemini-api-key
```

---

## 🎯 Рекомендации

**Для локальной разработки:**
```bash
# Используйте mock-провайдер (по умолчанию)
# Или настройте Gemini через user-secrets
dotnet user-secrets set "AI:Provider" "gemini"
dotnet user-secrets set "AI:Gemini:ApiKey" "YOUR_KEY"
```

**Для CI/CD и тестирования:**
```bash
# Используйте mock-провайдер
export AI__Provider=mock
```

**Для production:**
```bash
# Используйте переменные окружения или секреты
export AI__Provider=gemini
export AI__Gemini__ApiKey=YOUR_KEY
```

---

**Версия документа:** 1.0  
**Дата:** 2026-11-28  
**Статус:** ✅ Complete
