# CrowdQueue

Клиент-серверное приложение для коллективного формирования музыкального
плейлиста с системой пользовательского голосования

Итоговая аттестационная работа по программе профессиональной переподготовки
«Фронтенд и бэкенд разработка»

## Структура репозитория

```
CrowdQueue/
├── README.md                    — этот файл
├── backend/
│   └── CrowdQueue.Api/          — ASP.NET Core Minimal API (см. backend/CrowdQueue.Api/README.md)
└── frontend/                    — React + Vite (см. frontend/README.md)
```

## Запуск

Нужны два терминала — backend и frontend запускаются независимо

**1. Backend** (требуется .NET SDK 10):

```bash
cd backend/CrowdQueue.Api
dotnet restore
dotnet run
```

API поднимется на `http://localhost:5080`, документация — на
`http://localhost:5080/swagger`

**2. Frontend** (требуется Node.js):

```bash
cd frontend
npm install
npm run dev
```

Откроется на `http://127.0.0.1:5173/` и обратится к backend на порт 5080

При первом запуске в очереди уже будут несколько демонстрационных
треков(хранятся в `backend/CrowdQueue.Api/Data/playlist.json`) — это
сделано, чтобы сразу было видно сортировку, голоса и корону лидера, а не пустой экран