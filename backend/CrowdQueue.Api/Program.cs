using CrowdQueue.Api.Endpoints;
using CrowdQueue.Api.Middleware;
using CrowdQueue.Api.Services;

var builder = WebApplication.CreateBuilder(args);

//Имя CORS-политики вынесено в константу, чтобы не дублировать строку
//при регистрации политики и при подключении middleware
const string FrontendCorsPolicy = "AllowFrontendDev";

//Frontend (Vite dev server) и backend во время разработки работают на разных
//портах, то есть для браузера это разные origin — без CORS запросы fetch()
//с фронтенда будут заблокированы политикой Same-Origin.
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "CrowdQueue API",
        Version = "v1",
        Description = "Клиент-серверное приложение для коллективного формирования " +
                      "музыкального плейлиста с системой пользовательского голосования."
    });
});

builder.Services.AddCrowdQueueServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CrowdQueue API v1");
    });
}
else
{
    //В продакшене не отдаём клиенту стек-трейс — только нейтральное сообщение
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { message = "Внутренняя ошибка сервера." });
        });
    });
}

//Единообразные JSON-ответы для статусов, которые сам Minimal API формирует
//без участия наших обработчиков (например, 404 на несуществующий маршрут)
app.UseStatusCodePages(async statusCodeContext =>
{
    var response = statusCodeContext.HttpContext.Response;
    if (response.HasStarted)
    {
        return;
    }

    response.ContentType = "application/json; charset=utf-8";
    var message = response.StatusCode == StatusCodes.Status404NotFound
        ? "Маршрут не найден."
        : "Запрос не может быть обработан.";

    await response.WriteAsJsonAsync(new { message });
});

app.UseCors(FrontendCorsPolicy);
app.UseRequestLogging();

app.MapGet("/", () => Results.Content(
    """
    <!doctype html>
    <html lang="ru">
    <head>
        <meta charset="utf-8" />
        <title>CrowdQueue API</title>
    </head>
    <body style="font-family: system-ui, sans-serif; max-width: 640px; margin: 48px auto; line-height: 1.6; padding: 0 16px;">
        <h1>CrowdQueue API</h1>
        <p>Backend итоговой аттестационной работы: совместный музыкальный плейлист с пользовательским голосованием.</p>
        <p><a href="/swagger">Swagger UI</a> — документация и ручное тестирование маршрутов.</p>
        <ul>
            <li><code>POST /api/session</code> — войти под именем участника</li>
            <li><code>GET /api/playlist</code> — список треков и статистика (используется для поллинга)</li>
            <li><code>POST /api/tracks</code> — добавить трек</li>
            <li><code>POST /api/tracks/{id}/vote</code> — голос за / против трека</li>
            <li><code>DELETE /api/tracks/{id}</code> — удалить собственный трек</li>
        </ul>
    </body>
    </html>
    """,
    "text/html; charset=utf-8"));

app.MapPlaylistEndpoints();

app.Run();
