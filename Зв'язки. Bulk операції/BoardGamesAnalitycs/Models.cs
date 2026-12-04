namespace BoardGamesAnalitycs;

// Дати читаємо як текст (так їх зберігає EF Core у SQLite) і самі перетворюємо на DateTime.
public class SessionRow
{
    public long SessionId { get; set; }
    public string Title { get; set; } = "";
    public string Date { get; set; } = "";
    public long DurationMinutes { get; set; }
    public string? FullName { get; set; }
}

public class GameHours
{
    public string Title { get; set; } = "";
    public double Hours { get; set; }
}

public class MemberMinutes
{
    public string FullName { get; set; } = "";
    public long Minutes { get; set; }
}

public class TotalStats
{
    public long SessionsCount { get; set; }
    public long TotalMinutes { get; set; }
}
