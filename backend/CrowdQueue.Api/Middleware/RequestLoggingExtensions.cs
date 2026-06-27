namespace CrowdQueue.Api.Middleware;

public static class RequestLoggingExtensions
{
    //Подключает RequestLoggingMiddleware в конвейер обработки запросов
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestLoggingMiddleware>();
    }
}
