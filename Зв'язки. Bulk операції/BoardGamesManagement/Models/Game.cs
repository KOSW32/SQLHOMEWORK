namespace BoardGamesManagement.Models;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }

    /// <summary>One-to-many: одна гра — багато сесій.</summary>
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
