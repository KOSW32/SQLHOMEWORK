using System.Text;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using var db = new ShelterContext();
db.Database.EnsureCreated();
var repo = new DogRepository(db);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Притулок для собак ===");
    Console.WriteLine("1. Додати собаку");
    Console.WriteLine("2. Усі собаки");
    Console.WriteLine("3. Собаки, що ще в притулку");
    Console.WriteLine("4. Собаки, яких забрали");
    Console.WriteLine("5. Пошук за кличкою");
    Console.WriteLine("6. Пошук за Id");
    Console.WriteLine("7. Пошук за породою");
    Console.WriteLine("8. Позначити собаку як забрану");
    Console.WriteLine("0. Вихід");
    Console.Write("Ваш вибір: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": AddDog(); break;
        case "2": PrintDogs(repo.GetAll()); break;
        case "3": PrintDogs(repo.GetInShelter()); break;
        case "4": PrintDogs(repo.GetAdopted()); break;
        case "5": PrintDogs(repo.FindByName(ReadNonEmpty("Кличка: "))); break;
        case "6": SearchById(); break;
        case "7": PrintDogs(repo.FindByBreed(ReadNonEmpty("Порода: "))); break;
        case "8": Adopt(); break;
        case "0": return;
        default: Console.WriteLine("Невірний вибір, спробуйте ще раз."); break;
    }
}

void AddDog()
{
    var name = ReadNonEmpty("Кличка: ");
    var age = ReadInt("Вік (років): ", min: 0, max: 40);
    var breed = ReadNonEmpty("Порода: ");
    var dog = repo.Add(name, age, breed);
    Console.WriteLine($"Собаку додано. Id = {dog.Id}");
}

void SearchById()
{
    var id = ReadInt("Id: ", min: 1);
    var dog = repo.FindById(id);
    PrintDogs(dog is null ? new List<Dog>() : new List<Dog> { dog });
}

void Adopt()
{
    var id = ReadInt("Id собаки, яку забрали: ", min: 1);
    Console.WriteLine(repo.MarkAsAdopted(id)
        ? "Статус оновлено: собаку забрали."
        : "Собаку не знайдено або її вже забрали.");
}

void PrintDogs(List<Dog> dogs)
{
    if (dogs.Count == 0)
    {
        Console.WriteLine("Нічого не знайдено.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"{"Id",-5}{"Кличка",-20}{"Вік",-6}{"Порода",-25}{"Статус"}");
    Console.WriteLine(new string('-', 70));
    foreach (var d in dogs)
    {
        var status = d.IsAdopted ? "Забрали" : "В притулку";
        Console.WriteLine($"{d.Id,-5}{d.Name,-20}{d.Age,-6}{d.Breed,-25}{status}");
    }
    Console.WriteLine($"Всього: {dogs.Count}");
}

string ReadNonEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
        Console.WriteLine("Значення не може бути порожнім.");
    }
}

int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var n) && n >= min && n <= max) return n;
        Console.WriteLine($"Введіть ціле число від {min} до {max}.");
    }
}

// ---------- Модель ----------
public class Dog
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // Кличка
    public int Age { get; set; }                        // Вік
    public string Breed { get; set; } = string.Empty;  // Порода
    public bool IsAdopted { get; set; } = false;       // false за замовчуванням
}

// ---------- Контекст БД ----------
public class ShelterContext : DbContext
{
    public DbSet<Dog> Dogs => Set<Dog>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=shelter.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dog>(e =>
        {
            e.Property(d => d.Name).IsRequired().HasMaxLength(100);
            e.Property(d => d.Breed).IsRequired().HasMaxLength(100);
            e.Property(d => d.IsAdopted).HasDefaultValue(false);
        });
    }
}

// ---------- Робота з даними ----------
public class DogRepository
{
    private readonly ShelterContext _db;

    public DogRepository(ShelterContext db) => _db = db;

    public Dog Add(string name, int age, string breed)
    {
        var dog = new Dog { Name = name.Trim(), Age = age, Breed = breed.Trim() };
        _db.Dogs.Add(dog);
        _db.SaveChanges();
        return dog;
    }

    public List<Dog> GetAll() => _db.Dogs.OrderBy(d => d.Id).ToList();

    public List<Dog> GetInShelter() =>
        _db.Dogs.Where(d => !d.IsAdopted).OrderBy(d => d.Id).ToList();

    public List<Dog> GetAdopted() =>
        _db.Dogs.Where(d => d.IsAdopted).OrderBy(d => d.Id).ToList();

    public Dog? FindById(int id) => _db.Dogs.Find(id);

    // Фільтрація в пам'яті, щоб пошук не залежав від регістру (SQLite не вміє це для кирилиці)
    public List<Dog> FindByName(string name) =>
        _db.Dogs.AsEnumerable()
            .Where(d => d.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(d => d.Id).ToList();

    public List<Dog> FindByBreed(string breed) =>
        _db.Dogs.AsEnumerable()
            .Where(d => d.Breed.Contains(breed.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(d => d.Id).ToList();

    public bool MarkAsAdopted(int id)
    {
        var dog = _db.Dogs.Find(id);
        if (dog is null || dog.IsAdopted) return false;
        dog.IsAdopted = true;
        _db.SaveChanges();
        return true;
    }
}
