namespace BoardGamesManagement.Models;

/// <summary>Таблиця зв'язку MembersSessions (Id, MemberId, SessionId).</summary>
public class MemberSession
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int SessionId { get; set; }
    public Session Session { get; set; } = null!;
}
