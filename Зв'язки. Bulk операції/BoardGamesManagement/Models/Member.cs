namespace BoardGamesManagement.Models;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public DateTime JoinDate { get; set; }

    /// <summary>Many-to-many: учасник бере участь у багатьох сесіях.</summary>
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    public ICollection<MemberSession> MemberSessions { get; set; } = new List<MemberSession>();
}
