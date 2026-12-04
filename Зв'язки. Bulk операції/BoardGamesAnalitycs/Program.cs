using System.Globalization;
using System.Text;
using BoardGamesAnalitycs;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Шлях до БД: аргумент командного рядка або та сама БД, що створює BoardGamesManagement
var dbPath = args.Length > 0
    ? args[0]
    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                   "BoardGames", "boardgames.db");

if (!File.Exists(dbPath))
{
    Console.WriteLine($"Файл БД не знайдено: {dbPath}");
    Console.WriteLine("Спочатку запустіть BoardGamesManagement і створіть та заповніть БД.");
    return;
}

var repo = new AnalyticsRepository(dbPath);
var period = new Period();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== BoardGamesAnalitycs (Dapper) =====");
    Console.WriteLine($"Період: {period}");
    Console.WriteLine("1. Усі сесії");
    Console.WriteLine("2. Топ-3 ігор за кількістю зіграних годин");
    Console.WriteLine("3. Рейтинг учасників за хвилинами");
    Console.WriteLine("4. Загальна статистика");
    Console.WriteLine("5. Задати період (від дати до дати)");
    Console.WriteLine("6. Скинути період (весь час)");
    Console.WriteLine("0. Вихід");
    Console.Write("Ваш вибір: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": ShowSessions(); break;
        case "2": ShowTopGames(); break;
        case "3": ShowMembersRating(); break;
        case "4": ShowTotals(); break;
        case "5": SetPeriod(); break;
        case "6": period = new Period(); break;
        case "0": return;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

void ShowSessions()
{
    var rows = repo.GetSessionRows(period);
    if (rows.Count == 0) { Console.WriteLine("Сесій не знайдено."); return; }

    foreach (var session in rows.GroupBy(r => r.SessionId))
    {
        var first = session.First();
        var date = DateTime.Parse(first.Date, CultureInfo.InvariantCulture);
        var members = string.Join(", ", session.Where(r => r.FullName != null).Select(r => r.FullName));
        Console.WriteLine($"{date:dd.MM.yyyy HH:mm} | {first.Title} | {first.DurationMinutes} хв | Учасники: {members}");
    }
}

void ShowTopGames()
{
    var top = repo.GetTopGamesByHours(period);
    if (top.Count == 0) { Console.WriteLine("Даних немає."); return; }

    for (var i = 0; i < top.Count; i++)
        Console.WriteLine($"{i + 1}. {top[i].Title} – {top[i].Hours:0.##} год");
}

void ShowMembersRating()
{
    var rating = repo.GetMembersRating(period);
    if (rating.Count == 0) { Console.WriteLine("Даних немає."); return; }

    foreach (var m in rating)
        Console.WriteLine($"{m.FullName} – {m.Minutes} хв");
}

void ShowTotals()
{
    var stats = repo.GetTotalStats(period);
    Console.WriteLine($"Кількість сесій: {stats.SessionsCount}");
    Console.WriteLine($"Загальна тривалість: {stats.TotalMinutes} хв ({stats.TotalMinutes / 60} год {stats.TotalMinutes % 60} хв)");
}

void SetPeriod()
{
    Console.WriteLine("Формат дати: дд.мм.рррр. Порожній ввід — без обмеження.");
    var from = ReadDate("Від: ");
    var to = ReadDate("До (включно): ");

    if (from.HasValue && to.HasValue && from > to)
    {
        Console.WriteLine("Дата «від» пізніша за «до» — період не змінено.");
        return;
    }
    period = new Period { From = from, To = to };
}

DateTime? ReadDate(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var text = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(text)) return null;
        if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;
        Console.WriteLine("Невірний формат, приклад: 25.11.2026");
    }
}
