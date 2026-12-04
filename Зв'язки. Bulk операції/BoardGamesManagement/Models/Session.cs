namespace BoardGamesManagement.Models;

public class Session
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
    public DateTime Date { get; set; }
    public int DurationMinutes { get; set; }

    /// <summary>Many-to-many: у сесії беруть участь багато учасників.</summary>
    public ICollection<Member> Members { get; set; } = new List<Member>();
    public ICollection<MemberSession> MemberSessions { get; set; } = new List<MemberSession>();
}
