using CrowdQueue.Api.Models.Dto;

namespace CrowdQueue.Api.Services;

// Бизнес-логика плейлиста: регистрация участников, добавление треков,
// голосование с переключением и удаление собственных треков.
// Реализация должна быть потокобезопасной — к Minimal API одновременно
// могут прийти несколько запросов от разных участников
public interface IPlaylistService
{
    //Регистрирует имя участника в списке участников, если его там ещё не было
    void RegisterParticipant(string username);

    //Добавляет новый трек от имени участника и возвращает свежий снимок плейлиста
    PlaylistSnapshot CreateTrack(string title, string artist, string username);

    // Пытается применить голос к треку с переключением:
    // повторный голос в ту же сторону снимает его, голос в противоположную сторону — меняет
    // Возвращает false, если трек с таким id не найден
    bool TryVote(string trackId, string username, int direction, out PlaylistSnapshot snapshot);

    //Удаляет трек, если он существует и принадлежит указанному участнику
    DeleteResult DeleteTrack(string trackId, string username, out PlaylistSnapshot? snapshot);

    //Возвращает текущий снимок плейлиста (для GET-запроса и поллинга)
    PlaylistSnapshot GetSnapshot(string? username);
}
