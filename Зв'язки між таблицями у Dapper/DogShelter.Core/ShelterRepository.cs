using Microsoft.Data.Sqlite;

namespace DogShelter.Core;

public class ShelterRepository
{
    private readonly string _connectionString;

    public static string DefaultDbPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DogShelter", "shelter.db");

    public string DbPath { get; }

    public ShelterRepository(string? dbPath = null)
    {
        DbPath = dbPath ?? DefaultDbPath;
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
        _connectionString = new SqliteConnectionStringBuilder { DataSource = DbPath }.ToString();
        InitDatabase();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();

        // у SQLite зовнішні ключі треба вмикати для кожного з'єднання
        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();
        return connection;
    }

    private void InitDatabase()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Adopters (
                Id    INTEGER PRIMARY KEY AUTOINCREMENT,
                Name  TEXT NOT NULL,
                Phone TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Dogs (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Name      TEXT    NOT NULL,
                Age       INTEGER NOT NULL,
                Breed     TEXT    NOT NULL,
                IsAdopted INTEGER NOT NULL DEFAULT 0,
                AdopterId INTEGER NULL,
                FOREIGN KEY (AdopterId) REFERENCES Adopters(Id)
            );
            """;
        cmd.ExecuteNonQuery();
    }

    // ===================== Dogs =====================

    private const string DogSelect = """
        SELECT d.Id, d.Name, d.Age, d.Breed, d.IsAdopted, d.AdopterId, a.Name, a.Phone
        FROM Dogs d
        LEFT JOIN Adopters a ON a.Id = d.AdopterId
        """;

    private List<Dog> QueryDogs(string where = "", Action<SqliteCommand>? bind = null)
    {
        var dogs = new List<Dog>();
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = $"{DogSelect} {where} ORDER BY d.Id";
        bind?.Invoke(cmd);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var dog = new Dog
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Age = reader.GetInt32(2),
                Breed = reader.GetString(3),
                IsAdopted = reader.GetInt32(4) != 0,
                AdopterId = reader.IsDBNull(5) ? null : reader.GetInt32(5)
            };
            if (dog.AdopterId is int adopterId)
            {
                dog.Adopter = new Adopter
                {
                    Id = adopterId,
                    Name = reader.GetString(6),
                    Phone = reader.GetString(7)
                };
            }
            dogs.Add(dog);
        }
        return dogs;
    }

    public Dog AddDog(string name, int age, string breed)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Dogs (Name, Age, Breed, IsAdopted, AdopterId)
            VALUES ($name, $age, $breed, 0, NULL);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("$name", name);
        cmd.Parameters.AddWithValue("$age", age);
        cmd.Parameters.AddWithValue("$breed", breed);
        var id = Convert.ToInt32(cmd.ExecuteScalar());
        return new Dog { Id = id, Name = name, Age = age, Breed = breed };
    }

    public List<Dog> GetAllDogs() => QueryDogs();

    public List<Dog> GetDogsInShelter() => QueryDogs("WHERE d.IsAdopted = 0");

    public List<Dog> GetAdoptedDogs() => QueryDogs("WHERE d.IsAdopted = 1");

    public Dog? GetDogById(int id) =>
        QueryDogs("WHERE d.Id = $id", c => c.Parameters.AddWithValue("$id", id)).FirstOrDefault();

    // Пошук у C# — щоб ігнорувати регістр і для кирилиці (LIKE в SQLite робить це лише для ASCII)
    public List<Dog> FindDogsByName(string name) =>
        GetAllDogs().Where(d => d.Name.Contains(name, StringComparison.CurrentCultureIgnoreCase)).ToList();

    public List<Dog> FindDogsByBreed(string breed) =>
        GetAllDogs().Where(d => d.Breed.Contains(breed, StringComparison.CurrentCultureIgnoreCase)).ToList();

    // ===================== Adopters =====================

    public Adopter AddAdopter(string name, string phone)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT INTO Adopters (Name, Phone) VALUES ($name, $phone); SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$name", name);
        cmd.Parameters.AddWithValue("$phone", phone);
        var id = Convert.ToInt32(cmd.ExecuteScalar());
        return new Adopter { Id = id, Name = name, Phone = phone };
    }

    public Adopter? GetAdopterById(int id)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Phone FROM Adopters WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return new Adopter { Id = reader.GetInt32(0), Name = reader.GetString(1), Phone = reader.GetString(2) };
    }

    /// <summary>Усі опікуни разом із собаками, яких вони забрали.</summary>
    public List<Adopter> GetAllAdopters()
    {
        var adopters = new List<Adopter>();
        using (var connection = Open())
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, Name, Phone FROM Adopters ORDER BY Id";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                adopters.Add(new Adopter
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Phone = reader.GetString(2)
                });
            }
        }

        var adoptedDogs = QueryDogs("WHERE d.AdopterId IS NOT NULL");
        foreach (var adopter in adopters)
        {
            adopter.Dogs = adoptedDogs.Where(d => d.AdopterId == adopter.Id).ToList();
        }
        return adopters;
    }

    // ===================== Адопція =====================

    /// <summary>Опікун забирає собаку: IsAdopted = true, AdopterId = опікун.</summary>
    public AdoptResult Adopt(int dogId, int adopterId)
    {
        var dog = GetDogById(dogId);
        if (dog is null) return AdoptResult.DogNotFound;
        if (dog.IsAdopted) return AdoptResult.AlreadyAdopted;
        if (GetAdopterById(adopterId) is null) return AdoptResult.AdopterNotFound;

        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Dogs SET IsAdopted = 1, AdopterId = $adopterId WHERE Id = $dogId AND IsAdopted = 0";
        cmd.Parameters.AddWithValue("$adopterId", adopterId);
        cmd.Parameters.AddWithValue("$dogId", dogId);
        return cmd.ExecuteNonQuery() > 0 ? AdoptResult.Success : AdoptResult.AlreadyAdopted;
    }
}
