namespace CrowdQueue.Api.Models.Dto;

//Трек в том виде, в котором он отдаётся клиенту: без чужих имён в словаре
//голосов (приватность участников), но с уже посчитанным рейтингом и личным
//голосом текущего пользователя — фронтенду не нужно ничего пересчитывать
public record TrackResponse(
    string Id,
    string Title,
    string Artist,
    string AddedBy,
    int Score,
    int VotesCount,
    int? MyVote,
    bool IsTop,
    DateTime CreatedAtUtc);

 //Агрегированная статистика для панели статистики на фронтенде
public record PlaylistStats(int TrackCount, int ParticipantCount, int TotalVotes);

//"Снимок" всего плейлиста — треки уже отсортированы по рейтингу и статистика
//посчитана. Этот же объект возвращается из всех мутирующих эндпоинтов,
//чтобы фронтенду не приходилось вручную обновлять локальное состояние
//после каждого действия — достаточно просто подставить новый снимок.

public record PlaylistSnapshot(IReadOnlyList<TrackResponse> Tracks, PlaylistStats Stats);

 //Ответ на успешный вход — помимо имени сразу отдаём актуальный снимок плейлиста
public record SessionResponse(string Username, IReadOnlyList<TrackResponse> Tracks, PlaylistStats Stats);

 //Единый формат тела ошибки для всех 4xx/5xx ответов API
public record ApiError(string Message);
