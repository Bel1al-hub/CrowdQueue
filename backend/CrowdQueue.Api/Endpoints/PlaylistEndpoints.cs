using CrowdQueue.Api.Models.Dto;
using CrowdQueue.Api.Services;

namespace CrowdQueue.Api.Endpoints;

//Все HTTP-маршруты приложения собраны здесь и подключаются к WebApplication
//одним вызовом app.MapPlaylistEndpoints() — это держит Program.cs коротким
//и читаемым, при этом без перехода на полноценные MVC-контроллеры
public static class PlaylistEndpoints
{
    private const int MinNameLength = 2;
    private const int MaxNameLength = 24;
    private const int MaxTrackFieldLength = 80;

    public static void MapPlaylistEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        api.MapPost("/session", PostSession)
            .WithName("Login")
            .WithSummary("Войти под именем участника (без пароля) и получить текущий плейлист.");

        api.MapGet("/playlist", GetPlaylist)
            .WithName("GetPlaylist")
            .WithSummary("Получить отсортированный список треков и статистику. Используется для поллинга.");

        api.MapPost("/tracks", PostTrack)
            .WithName("CreateTrack")
            .WithSummary("Добавить трек в общую очередь.");

        api.MapPost("/tracks/{id}/vote", PostVote)
            .WithName("VoteForTrack")
            .WithSummary("Проголосовать за трек. Повторный голос в ту же сторону снимает его.");

        api.MapDelete("/tracks/{id}", DeleteTrack)
            .WithName("DeleteTrack")
            .WithSummary("Удалить трек. Доступно только автору трека.");
    }

    private static IResult PostSession(LoginRequest request, IPlaylistService playlist)
    {
        var username = Normalize(request.Username);
        if (!IsValidName(username))
        {
            return Results.BadRequest(new ApiError(
                $"Имя участника должно быть от {MinNameLength} до {MaxNameLength} символов."));
        }

        playlist.RegisterParticipant(username);
        var snapshot = playlist.GetSnapshot(username);

        return Results.Ok(new SessionResponse(username, snapshot.Tracks, snapshot.Stats));
    }

    private static IResult GetPlaylist(IPlaylistService playlist, string? username)
    {
        var normalized = string.IsNullOrWhiteSpace(username) ? null : username.Trim();
        return Results.Ok(playlist.GetSnapshot(normalized));
    }

    private static IResult PostTrack(CreateTrackRequest request, IPlaylistService playlist)
    {
        var username = Normalize(request.Username);
        var title = Normalize(request.Title);
        var artist = Normalize(request.Artist);

        if (!IsValidName(username))
        {
            return Results.BadRequest(new ApiError("Сначала нужно войти под именем участника."));
        }

        if (string.IsNullOrEmpty(title) || title.Length > MaxTrackFieldLength)
        {
            return Results.BadRequest(new ApiError($"Укажите название трека (до {MaxTrackFieldLength} символов)."));
        }

        if (string.IsNullOrEmpty(artist) || artist.Length > MaxTrackFieldLength)
        {
            return Results.BadRequest(new ApiError($"Укажите исполнителя (до {MaxTrackFieldLength} символов)."));
        }

        var snapshot = playlist.CreateTrack(title, artist, username);
        return Results.Json(snapshot, statusCode: StatusCodes.Status201Created);
    }

    private static IResult PostVote(string id, VoteRequest request, IPlaylistService playlist)
    {
        var username = Normalize(request.Username);
        if (!IsValidName(username))
        {
            return Results.BadRequest(new ApiError("Сначала нужно войти под именем участника."));
        }

        if (request.Direction is not (1 or -1))
        {
            return Results.BadRequest(new ApiError("Направление голоса должно быть 1 (за) или -1 (против)."));
        }

        var found = playlist.TryVote(id, username, request.Direction, out var snapshot);

        return found
            ? Results.Ok(snapshot)
            : Results.NotFound(new ApiError("Трек не найден — возможно, его уже удалили."));
    }

    private static IResult DeleteTrack(string id, string? username, IPlaylistService playlist)
    {
        var normalized = Normalize(username);
        if (!IsValidName(normalized))
        {
            return Results.BadRequest(new ApiError("Не указано имя участника."));
        }

        var result = playlist.DeleteTrack(id, normalized, out var snapshot);

        return result switch
        {
            DeleteResult.Success => Results.Ok(snapshot),
            DeleteResult.NotFound => Results.NotFound(new ApiError("Трек не найден — возможно, его уже удалили.")),
            DeleteResult.Forbidden => Results.Json(
                new ApiError("Удалить можно только трек, добавленный вами."),
                statusCode: StatusCodes.Status403Forbidden),
            _ => Results.Problem("Неизвестная ошибка при удалении трека.")
        };
    }

    private static string Normalize(string? value) => (value ?? string.Empty).Trim();

    private static bool IsValidName(string value) => value.Length is >= MinNameLength and <= MaxNameLength;
}
