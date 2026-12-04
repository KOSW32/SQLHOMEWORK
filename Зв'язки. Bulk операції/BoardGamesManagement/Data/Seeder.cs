using BoardGamesManagement.Models;

namespace BoardGamesManagement.Data;

public static class Seeder
{
    /// <summary>Заповнює порожню БД: 5 учасників, 5 ігор та випадково згенеровані сесії.</summary>
    /// <returns>false, якщо БД уже містить дані.</returns>
    public static bool Seed(BoardGamesContext db, int sessionsCount = 20)
    {
        if (db.Games.Any() || db.Members.Any() || db.Sessions.Any()) return false;

        var today = DateTime.Today;

        var members = new List<Member>
        {
            new() { FullName = "Іваненко Олександр Петрович", JoinDate = today.AddDays(-400) },
            new() { FullName = "Петренко Марія Іванівна",     JoinDate = today.AddDays(-330) },
            new() { FullName = "Коваленко Андрій Сергійович", JoinDate = today.AddDays(-260) },
            new() { FullName = "Шевченко Оксана Миколаївна",  JoinDate = today.AddDays(-190) },
            new() { FullName = "Бондаренко Дмитро Олегович",  JoinDate = today.AddDays(-120) }
        };

        var games = new List<Game>
        {
            new() { Title = "Catan",          Genre = "Стратегія",  MinPlayers = 3, MaxPlayers = 4 },
            new() { Title = "Carcassonne",    Genre = "Стратегія",  MinPlayers = 2, MaxPlayers = 5 },
            new() { Title = "Dixit",          Genre = "Асоціації",  MinPlayers = 3, MaxPlayers = 6 },
            new() { Title = "Ticket to Ride", Genre = "Сімейна",    MinPlayers = 2, MaxPlayers = 5 },
            new() { Title = "Pandemic",       Genre = "Кооператив", MinPlayers = 2, MaxPlayers = 4 }
        };

        db.Members.AddRange(members);
        db.Games.AddRange(games);

        var rnd = new Random();
        for (var i = 0; i < sessionsCount; i++)
        {
            var game = games[rnd.Next(games.Count)];
            var date = today.AddDays(-rnd.Next(0, 90)).AddHours(rnd.Next(10, 21)); // без секунд
            var duration = 30 + 15 * rnd.Next(0, 13);                              // 30..210 хв

            var maxParticipants = Math.Min(game.MaxPlayers, members.Count);
            var participantsCount = rnd.Next(game.MinPlayers, maxParticipants + 1);
            var participants = members.OrderBy(_ => rnd.Next()).Take(participantsCount);

            var session = new Session { Game = game, Date = date, DurationMinutes = duration };
            foreach (var member in participants)
            {
                session.MemberSessions.Add(new MemberSession { Member = member });
            }
            db.Sessions.Add(session);
        }

        db.SaveChanges();
        return true;
    }
}
