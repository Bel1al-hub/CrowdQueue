namespace CrowdQueue.Api.Models;


//Доменная модель трека в общем плейлисте
//Votes хранит пары "имя участника -> направление его голоса" (+1 или -1).
//Благодаря этому при повторном голосовании легко определить:
//повторный клик по той же кнопке снимает голос, клик по противоположной — меняет его
public class Track
{
    public string Id { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Artist { get; set; } = string.Empty;

    //Имя участника, который добавил трек (нужно для проверки прав на удаление)
    public string AddedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public Dictionary<string, int> Votes { get; set; } = new();

    //Суммарный рейтинг трека: сумма всех +1 и -1
    public int Score => Votes.Values.Sum();
}
