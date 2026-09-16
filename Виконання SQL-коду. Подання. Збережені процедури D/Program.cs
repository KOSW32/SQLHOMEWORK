using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MovieCatalogApp.Data;
using MovieCatalogApp.Repositories;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не знайдено рядок підключення DefaultConnection.");

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer(connectionString);

using var context = new AppDbContext(optionsBuilder.Options);

var userRepo = new UserRepository(context);
var movieRepo = new MovieRepository(context);
var dapperRepo = new DapperRepository(connectionString);

await RunMenuAsync();

async Task RunMenuAsync()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("==== Меню ====");
        Console.WriteLine(" 1  - Користувачі: список (EF Core)");
        Console.WriteLine(" 2  - Користувачі: додати (EF Core)");
        Console.WriteLine(" 3  - Користувачі: оновити");
        Console.WriteLine(" 4  - Користувачі: видалити");
        Console.WriteLine(" 5  - Фільми: список");
        Console.WriteLine(" 6  - Фільми: додати");
        Console.WriteLine(" 7  - Фільми: оновити");
        Console.WriteLine(" 8  - Фільми: видалити");
        Console.WriteLine(" 9  - Подання: користувачі + додані фільми (Dapper)");
        Console.WriteLine("10  - Додати користувача через ЗБЕРЕЖЕНУ ПРОЦЕДУРУ (Dapper)");
        Console.WriteLine(" 0  - Вихід");
        Console.Write("Ваш вибір: ");

        var choice = Console.ReadLine();
        Console.WriteLine();

        try
        {
            switch (choice)
            {
                case "1":
                    foreach (var u in await userRepo.GetAllAsync())
                        Console.WriteLine($"[{u.Id}] {u.UserName} ({u.Email}) — фільмів додано: {u.Movies.Count}");
                    break;

                case "2":
                    Console.Write("Ім'я користувача: ");
                    var uName = Console.ReadLine() ?? "";
                    Console.Write("Email: ");
                    var uEmail = Console.ReadLine() ?? "";
                    var newUser = await userRepo.AddAsync(uName, uEmail);
                    Console.WriteLine($"Додано користувача з Id={newUser.Id}");
                    break;

                case "3":
                    Console.Write("Id користувача: ");
                    var updId = int.Parse(Console.ReadLine()!);
                    Console.Write("Нове ім'я: ");
                    var updName = Console.ReadLine() ?? "";
                    Console.Write("Новий email: ");
                    var updEmail = Console.ReadLine() ?? "";
                    Console.WriteLine(await userRepo.UpdateAsync(updId, updName, updEmail) ? "Оновлено." : "Користувача не знайдено.");
                    break;

                case "4":
                    Console.Write("Id користувача: ");
                    var delUId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await userRepo.DeleteAsync(delUId) ? "Видалено." : "Користувача не знайдено.");
                    break;

                case "5":
                    foreach (var m in await movieRepo.GetAllAsync())
                        Console.WriteLine($"[{m.Id}] {m.Title} ({m.Year}) — додав: {m.AddedByUser?.UserName}");
                    break;

                case "6":
                    Console.Write("Назва фільму: ");
                    var mTitle = Console.ReadLine() ?? "";
                    Console.Write("Рік (можна пусто): ");
                    var yearRaw = Console.ReadLine();
                    int? year = int.TryParse(yearRaw, out var y) ? y : null;
                    Console.Write("Id користувача, який додає: ");
                    var addedBy = int.Parse(Console.ReadLine()!);
                    var newMovie = await movieRepo.AddAsync(mTitle, year, addedBy);
                    Console.WriteLine($"Додано фільм з Id={newMovie.Id}");
                    break;

                case "7":
                    Console.Write("Id фільму: ");
                    var movId = int.Parse(Console.ReadLine()!);
                    Console.Write("Нова назва: ");
                    var newTitle = Console.ReadLine() ?? "";
                    Console.Write("Новий рік (можна пусто): ");
                    var yr = Console.ReadLine();
                    int? newYear = int.TryParse(yr, out var y2) ? y2 : null;
                    Console.Write("Id користувача (власника): ");
                    var ownerId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await movieRepo.UpdateAsync(movId, newTitle, newYear, ownerId) ? "Оновлено." : "Фільм не знайдено.");
                    break;

                case "8":
                    Console.Write("Id фільму: ");
                    var delMId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await movieRepo.DeleteAsync(delMId) ? "Видалено." : "Фільм не знайдено.");
                    break;

                case "9":
                    var view = await dapperRepo.GetUserMoviesAsync();
                    if (view.Count == 0)
                        Console.WriteLine("Подання порожнє (ще ніхто не додав жодного фільму).");
                    foreach (var row in view)
                        Console.WriteLine($"{row.UserName} — {row.MovieTitle} ({row.Year})");
                    break;

                case "10":
                    Console.Write("Ім'я нового користувача: ");
                    var procName = Console.ReadLine() ?? "";
                    Console.Write("Email: ");
                    var procEmail = Console.ReadLine() ?? "";
                    var newId = await dapperRepo.AddUserAsync(procName, procEmail);
                    Console.WriteLine($"Користувача додано через sp_AddUser, новий Id={newId}");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}
