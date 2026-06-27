using System.Text.Json;
using CrowdQueue.Api.Models;
using CrowdQueue.Api.Models.Dto;
using System.Text.Encodings.Web;

namespace CrowdQueue.Api.Services;

//Хранит состояние плейлиста в памяти процесса и при каждом изменении
//синхронно сохраняет его в Data/playlist.json
public sealed class PlaylistService : IPlaylistService
{
   private static readonly JsonSerializerOptions FileSerializerOptions = new()
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

    private readonly object _lock = new();
    private readonly string _storagePath;
    private readonly ILogger<PlaylistService> _logger;
    private PlaylistState _state;

    public PlaylistService(IWebHostEnvironment environment, ILogger<PlaylistService> logger)
    {
        _logger = logger;
        _storagePath = Path.Combine(environment.ContentRootPath, "Data", "playlist.json");
        _state = LoadFromDisk();
    }

    public void RegisterParticipant(string username)
    {
        lock (_lock)
        {
            if (_state.Participants.Add(username))
            {
                Persist();
            }
        }
    }

    public PlaylistSnapshot CreateTrack(string title, string artist, string username)
    {
        lock (_lock)
        {
            _state.Participants.Add(username);

            var track = new Track
            {
                Id = Guid.NewGuid().ToString("N"),
                Title = title,
                Artist = artist,
                AddedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _state.Tracks.Add(track);
            Persist();

            return BuildSnapshot(username);
        }
    }

    public bool TryVote(string trackId, string username, int direction, out PlaylistSnapshot snapshot)
    {
        lock (_lock)
        {
            var track = _state.Tracks.FirstOrDefault(t => t.Id == trackId);
            if (track is null)
            {
                snapshot = BuildSnapshot(username);
                return false;
            }

            _state.Participants.Add(username);

            if (track.Votes.TryGetValue(username, out var existingDirection))
            {
                if (existingDirection == direction)
                {
                    //Повторный клик по той же кнопке — снимаем голос
                    track.Votes.Remove(username);
                }
                else
                {
                    //Клик по противоположной кнопке — меняем направление голоса
                    track.Votes[username] = direction;
                }
            }
            else
            {
                track.Votes[username] = direction;
            }

            Persist();
            snapshot = BuildSnapshot(username);
            return true;
        }
    }

    public DeleteResult DeleteTrack(string trackId, string username, out PlaylistSnapshot? snapshot)
    {
        lock (_lock)
        {
            var track = _state.Tracks.FirstOrDefault(t => t.Id == trackId);
            if (track is null)
            {
                snapshot = null;
                return DeleteResult.NotFound;
            }

            if (!string.Equals(track.AddedBy, username, StringComparison.Ordinal))
            {
                snapshot = null;
                return DeleteResult.Forbidden;
            }

            _state.Tracks.Remove(track);
            Persist();

            snapshot = BuildSnapshot(username);
            return DeleteResult.Success;
        }
    }

    public PlaylistSnapshot GetSnapshot(string? username)
    {
        lock (_lock)
        {
            return BuildSnapshot(username);
        }
    }

    
    //Сортирует треки по рейтингу (сначала самые "за"), при равенстве — по
    //времени добавления (кто раньше предложил, тот выше), и преобразует
    //их в TrackResponse с учётом того, кто именно сейчас смотрит список
    private PlaylistSnapshot BuildSnapshot(string? username)
    {
        var ordered = _state.Tracks
            .OrderByDescending(t => t.Score)
            .ThenBy(t => t.CreatedAtUtc)
            .ToList();

        //Корону получает только реальный лидер с положительным рейтингом —
        //если все треки на нуле, явного лидера ещё нет
        var topTrackId = ordered.FirstOrDefault(t => t.Score > 0)?.Id;

        var trackResponses = new List<TrackResponse>(ordered.Count);
        foreach (var track in ordered)
        {
            int? myVote = null;
            if (username is not null && track.Votes.TryGetValue(username, out var direction))
            {
                myVote = direction;
            }

            trackResponses.Add(new TrackResponse(
                track.Id,
                track.Title,
                track.Artist,
                track.AddedBy,
                track.Score,
                track.Votes.Count,
                myVote,
                track.Id == topTrackId,
                track.CreatedAtUtc));
        }

        var stats = new PlaylistStats(
            TrackCount: _state.Tracks.Count,
            ParticipantCount: _state.Participants.Count,
            TotalVotes: _state.Tracks.Sum(t => t.Votes.Count));

        return new PlaylistSnapshot(trackResponses, stats);
    }

    private PlaylistState LoadFromDisk()
    {
        try
        {
            if (File.Exists(_storagePath))
            {
                var json = File.ReadAllText(_storagePath);
                var loaded = JsonSerializer.Deserialize<PlaylistState>(json);
                if (loaded is not null)
                {
                    return loaded;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Не удалось прочитать {Path}, приложение запустится с пустым плейлистом.",
                _storagePath);
        }

        return new PlaylistState();
    }

    private void Persist()
    {
        try
        {
            var directory = Path.GetDirectoryName(_storagePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(_state, FileSerializerOptions);
            File.WriteAllText(_storagePath, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось сохранить плейлист в {Path}.", _storagePath);
        }
    }
}
