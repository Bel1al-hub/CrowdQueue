namespace CrowdQueue.Api.Models;

//Полное состояние приложения, которое целиком сохраняется 
//в один JSON-файл (Data/playlist.json)
public class PlaylistState
{
    public List<Track> Tracks { get; set; } = new();

    //Множество имён всех когда-либо заходивших участников (для счётчика в статистике)
    public HashSet<string> Participants { get; set; } = new();
}
