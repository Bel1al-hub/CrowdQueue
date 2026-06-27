namespace CrowdQueue.Api.Models.Dto;

//Тело запроса POST /api/session — "вход" по имени, без пароля 
public record LoginRequest(string? Username);

//Тело запроса POST /api/tracks — добавление нового трека в очередь 
public record CreateTrackRequest(string? Title, string? Artist, string? Username);

/// Тело запроса POST /api/tracks/{id}/vote.
/// Direction может быть только 1 (голос "за") или -1 (голос "против")
public record VoteRequest(string? Username, int Direction);
