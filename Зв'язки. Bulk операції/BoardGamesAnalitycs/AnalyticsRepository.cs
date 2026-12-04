using Dapper;
using Microsoft.Data.Sqlite;

namespace BoardGamesAnalitycs;

public class AnalyticsRepository
{
    private readonly string _connectionString;

    public AnalyticsRepository(string dbPath)
    {
        // Mode=ReadOnly: аналітика лише читає дані
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadOnly
        }.ToString();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>1. Усі сесії: гра, учасники, дата, тривалість.</summary>
    public List<SessionRow> GetSessionRows(Period period)
    {
        var (filter, parameters) = period.Build("s.Date");
        var sql = $"""
            SELECT s.Id AS SessionId, g.Title AS Title, s.Date AS Date,
                   s.DurationMinutes AS DurationMinutes, m.FullName AS FullName
            FROM Sessions s
            JOIN Games g ON g.Id = s.GameId
            LEFT JOIN MembersSessions ms ON ms.SessionId = s.Id
            LEFT JOIN Members m ON m.Id = ms.MemberId
            WHERE 1 = 1 {filter}
            ORDER BY s.Date, s.Id, m.FullName
            """;

        using var connection = Open();
        return connection.Query<SessionRow>(sql, parameters).ToList();
    }

    /// <summary>2. Топ-3 ігор за кількістю зіграних годин.</summary>
    public List<GameHours> GetTopGamesByHours(Period period, int top = 3)
    {
        var (filter, parameters) = period.Build("s.Date");
        parameters.Add("Top", top);
        var sql = $"""
            SELECT g.Title AS Title, SUM(s.DurationMinutes) / 60.0 AS Hours
            FROM Sessions s
            JOIN Games g ON g.Id = s.GameId
            WHERE 1 = 1 {filter}
            GROUP BY g.Id, g.Title
            ORDER BY Hours DESC, g.Title
            LIMIT @Top
            """;

        using var connection = Open();
        return connection.Query<GameHours>(sql, parameters).ToList();
    }

    /// <summary>3. Рейтинг учасників за загальною кількістю хвилин (від найбільшого до найменшого).</summary>
    public List<MemberMinutes> GetMembersRating(Period period)
    {
        // умова періоду — в ON, щоб учасники без сесій теж лишились у рейтингу (з 0 хв)
        var (filter, parameters) = period.Build("s.Date");
        var sql = $"""
            SELECT m.FullName AS FullName, COALESCE(SUM(s.DurationMinutes), 0) AS Minutes
            FROM Members m
            LEFT JOIN MembersSessions ms ON ms.MemberId = m.Id
            LEFT JOIN Sessions s ON s.Id = ms.SessionId {filter}
            GROUP BY m.Id, m.FullName
            ORDER BY Minutes DESC, m.FullName
            """;

        using var connection = Open();
        return connection.Query<MemberMinutes>(sql, parameters).ToList();
    }

    /// <summary>4. Загальна статистика: кількість сесій і сумарна тривалість.</summary>
    public TotalStats GetTotalStats(Period period)
    {
        var (filter, parameters) = period.Build("Date");
        var sql = $"""
            SELECT COUNT(*) AS SessionsCount, COALESCE(SUM(DurationMinutes), 0) AS TotalMinutes
            FROM Sessions
            WHERE 1 = 1 {filter}
            """;

        using var connection = Open();
        return connection.QuerySingle<TotalStats>(sql, parameters);
    }
}
