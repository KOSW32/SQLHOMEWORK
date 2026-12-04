using Dapper;

namespace BoardGamesAnalitycs;

/// <summary>Необов'язковий період (від дати до дати включно).</summary>
public class Period
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    public bool IsSet => From.HasValue || To.HasValue;

    public override string ToString() => !IsSet
        ? "весь час"
        : $"{(From.HasValue ? From.Value.ToString("dd.MM.yyyy") : "...")} – {(To.HasValue ? To.Value.ToString("dd.MM.yyyy") : "...")}";

    /// <summary>
    /// Повертає фрагмент SQL виду " AND col >= @From AND col &lt; @ToExclusive" (або порожній рядок)
    /// та параметри лише для тих умов, що реально використані.
    /// </summary>
    public (string Sql, DynamicParameters Parameters) Build(string column)
    {
        var parameters = new DynamicParameters();
        var sql = "";

        if (From.HasValue)
        {
            sql += $" AND {column} >= @From";
            parameters.Add("From", From.Value.Date.ToString("yyyy-MM-dd HH:mm:ss"));
        }
        if (To.HasValue)
        {
            // "до" включно: беремо все, що менше за початок наступного дня
            sql += $" AND {column} < @ToExclusive";
            parameters.Add("ToExclusive", To.Value.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss"));
        }
        return (sql, parameters);
    }
}
