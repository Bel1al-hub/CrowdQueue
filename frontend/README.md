# CrowdQueue — frontend

React-клиент совместного музыкального плейлиста. Общается с backend
(`../backend/CrowdQueue.Api`) по REST API и обновляет очередь треков
поллингом раз в 4 секунды

## Запуск

```bash
npm install
npm run dev
```

По умолчанию фронтенд ждёт backend на `http://localhost:5080/api`
(порт зафиксирован в `backend/CrowdQueue.Api/Properties/launchSettings.json`).
Чтобы указать другой адрес, скопируйте `.env.example` в `.env.local`
и пропишите `VITE_API_BASE_URL`

**Backend нужно запустить отдельно** (`dotnet run` в папке
`backend/CrowdQueue.Api`) — без него экран входа выдаст ошибку
"Не удалось связаться с сервером"

## Проверка качества кода

```bash
npm run lint    # ESLint, в т.ч. правила eslint-plugin-react-hooks
npm run build   # прод-сборка — проверяет отсутствие ошибок импортов/синтаксиса
```