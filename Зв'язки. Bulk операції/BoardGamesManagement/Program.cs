using System.Text;
using BoardGamesManagement.Data;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using var db = new BoardGamesContext();
Console.WriteLine($"БД: {BoardGamesContext.DefaultDbPath}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== BoardGamesManagement (EF Core) =====");
    Console.WriteLine("1. Створити БД");
    Console.WriteLine("2. Заповнити БД даними (5 учасників, 5 ігор, випадкові сесії)");
    Console.WriteLine("3. Перестворити БД та заповнити (видалить усі дані!)");
    Console.WriteLine("4. Показати ігри");
    Console.WriteLine("5. Показати учасників");
    Console.WriteLine("6. Показати сесії");
    Console.WriteLine("0. Вихід");
    Console.Write("Ваш вибір: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            Console.WriteLine(db.Database.EnsureCreated() ? "БД створено." : "БД уже існує.");
            break;
        case "2":
            db.Database.EnsureCreated();
            Console.WriteLine(Seeder.Seed(db) ? "БД заповнено." : "БД уже містить дані — сідування пропущено.");
            break;
        case "3":
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            Seeder.Seed(db);
            Console.WriteLine("БД перестворено та заповнено.");
            break;
        case "4": ShowGames(); break;
        case "5": ShowMembers(); break;
        case "6": ShowSessions(); break;
        case "0": return;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

void ShowGames()
{
    if (!db.Database.CanConnect()) { Console.WriteLine("БД ще не створено."); return; }
    foreach (var g in db.Games.AsNoTracking().OrderBy(g => g.Id))
        Console.WriteLine($"[{g.Id}] {g.Title} | {g.Genre} | гравців: {g.MinPlayers}–{g.MaxPlayers}");
}

void ShowMembers()
{
    if (!db.Database.CanConnect()) { Console.WriteLine("БД ще не створено."); return; }
    foreach (var m in db.Members.AsNoTracking().OrderBy(m => m.Id))
        Console.WriteLine($"[{m.Id}] {m.FullName} | у клубі з {m.JoinDate:dd.MM.yyyy}");
}

void ShowSessions()
{
    if (!db.Database.CanConnect()) { Console.WriteLine("БД ще не створено."); return; }
    var sessions = db.Sessions
        .AsNoTracking()
        .Include(s => s.Game)
        .Include(s => s.Members)
        .OrderBy(s => s.Date)
        .ToList();

    foreach (var s in sessions)
    {
        var names = string.Join(", ", s.Members.Select(m => m.FullName));
        Console.WriteLine($"[{s.Id}] {s.Date:dd.MM.yyyy HH:mm} | {s.Game.Title} | {s.DurationMinutes} хв | {names}");
    }
    Console.WriteLine($"Всього сесій: {sessions.Count}");
}
