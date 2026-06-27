# CrowdQueue — backend

ASP.NET Core Minimal API. Хранит состояние плейлиста в JSON-файле
(`Data/playlist.json`) без базы данных и ORM — по той же схеме, что
отрабатывалась на практике с мини-API менеджера задач

## Запуск

```bash
dotnet restore
dotnet run
```

После запуска:

- `http://localhost:5080/` — стартовая страница с описанием и ссылками
- `http://localhost:5080/swagger` — Swagger UI для тестирования маршрутов

## Проверка качества кода

```bash
dotnet build
dotnet run
```