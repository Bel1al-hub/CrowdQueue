namespace CrowdQueue.Api.Services;

//Группирует регистрацию всех сервисов приложения в одном месте —
//тот же приём с extension-методом над IServiceCollection, что
//отрабатывался в практике про DI и жизненные циклы сервисов
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCrowdQueueServices(this IServiceCollection services)
    {
        services.AddSingleton<IPlaylistService, PlaylistService>();
        return services;
    }
}
