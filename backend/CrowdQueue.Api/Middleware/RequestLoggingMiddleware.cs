using System.Diagnostics;

namespace CrowdQueue.Api.Middleware;

//Логирует каждый запрос: метод, путь, итоговый код ответа и время обработки.
//Дополнительно проставляет заголовок X-Request-Id — по нему легко найти
//конкретный запрос в логах сервера, если на фронтенде что-то пошло не так
public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];

        //Заголовок нужно выставить до того, как начнётся запись тела ответа,
        //иначе ASP.NET Core выбросит исключение "response has already started".
        context.Response.Headers["X-Request-Id"] = requestId;

        await _next(context);

        stopwatch.Stop();

        _logger.LogInformation(
            "[{RequestId}] {Method} {Path} -> {StatusCode} ({ElapsedMs} мс)",
            requestId,
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
}
