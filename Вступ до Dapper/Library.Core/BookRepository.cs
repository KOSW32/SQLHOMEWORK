using Microsoft.Data.Sqlite;

namespace Library.Core;

/// <summary>
/// Робота з БД SQLite. Консольний застосунок і WinForms використовують один і той самий файл БД.
/// </summary>
public class BookRepository
{
    private readonly string _connectionString;

    public static string DefaultDbPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LibraryApp", "library.db");

    public string DbPath { get; }

    public BookRepository(string? dbPath = null)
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
        return connection;
    }

    private void InitDatabase()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Books (
                Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                Title  TEXT NOT NULL,
                Author TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    /// <summary>1. Додавання книги до БД</summary>
    public Book Add(string title, string author)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT INTO Books (Title, Author) VALUES ($title, $author); SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$title", title);
        cmd.Parameters.AddWithValue("$author", author);
        var id = Convert.ToInt32(cmd.ExecuteScalar());
        return new Book { Id = id, Title = title, Author = author };
    }

    /// <summary>2. Перегляд усіх книг</summary>
    public List<Book> GetAll()
    {
        var books = new List<Book>();
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Title, Author FROM Books ORDER BY Id";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2)
            });
        }
        return books;
    }

    /// <summary>3a. Пошук за назвою (частковий збіг, без урахування регістру, працює і з кирилицею)</summary>
    public List<Book> FindByTitle(string title) =>
        GetAll().Where(b => b.Title.Contains(title, StringComparison.CurrentCultureIgnoreCase)).ToList();

    /// <summary>3b. Пошук за автором (частковий збіг, без урахування регістру)</summary>
    public List<Book> FindByAuthor(string author) =>
        GetAll().Where(b => b.Author.Contains(author, StringComparison.CurrentCultureIgnoreCase)).ToList();

    /// <summary>3c. Пошук за Id</summary>
    public Book? GetById(int id)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Title, Author FROM Books WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return new Book
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            Author = reader.GetString(2)
        };
    }

    /// <summary>4. Видалення книги за Id. Повертає false, якщо книги немає.</summary>
    public bool Delete(int id)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Books WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    /// <summary>
    /// 5. Оновлення книги за Id (назва та/або автор).
    /// null означає «не змінювати» відповідне поле. Повертає false, якщо книги немає.
    /// </summary>
    public bool Update(int id, string? newTitle, string? newAuthor)
    {
        var existing = GetById(id);
        if (existing is null) return false;

        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Books SET Title = $title, Author = $author WHERE Id = $id";
        cmd.Parameters.AddWithValue("$title", newTitle ?? existing.Title);
        cmd.Parameters.AddWithValue("$author", newAuthor ?? existing.Author);
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
}
