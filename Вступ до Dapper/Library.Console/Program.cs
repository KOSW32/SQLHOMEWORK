using System.Text;
using Library.Core;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var repo = new BookRepository();
Console.WriteLine($"БД: {repo.DbPath}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== БІБЛІОТЕКА =====");
    Console.WriteLine("1. Додати книгу");
    Console.WriteLine("2. Переглянути всі книги");
    Console.WriteLine("3. Пошук за назвою");
    Console.WriteLine("4. Пошук за автором");
    Console.WriteLine("5. Пошук за Id");
    Console.WriteLine("6. Видалити книгу за Id");
    Console.WriteLine("7. Оновити книгу за Id");
    Console.WriteLine("0. Вихід");
    Console.Write("Ваш вибір: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": AddBook(); break;
        case "2": PrintBooks(repo.GetAll()); break;
        case "3": PrintBooks(repo.FindByTitle(ReadNonEmpty("Назва (або її частина): "))); break;
        case "4": PrintBooks(repo.FindByAuthor(ReadNonEmpty("Автор (або його частина): "))); break;
        case "5": FindById(); break;
        case "6": DeleteBook(); break;
        case "7": UpdateBook(); break;
        case "0": return;
        default: Console.WriteLine("Невірний вибір, спробуйте ще раз."); break;
    }
}

void AddBook()
{
    var title = ReadNonEmpty("Назва: ");
    var author = ReadNonEmpty("Автор: ");
    var book = repo.Add(title, author);
    Console.WriteLine($"Книгу додано: {book}");
}

void FindById()
{
    var id = ReadInt("Id: ");
    var book = repo.GetById(id);
    Console.WriteLine(book is null ? $"Книгу з Id={id} не знайдено." : book.ToString());
}

void DeleteBook()
{
    var id = ReadInt("Id книги для видалення: ");
    Console.WriteLine(repo.Delete(id) ? "Книгу видалено." : $"Книгу з Id={id} не знайдено.");
}

void UpdateBook()
{
    var id = ReadInt("Id книги для оновлення: ");
    var book = repo.GetById(id);
    if (book is null)
    {
        Console.WriteLine($"Книгу з Id={id} не знайдено.");
        return;
    }

    Console.WriteLine($"Поточна: {book}");
    Console.Write("Нова назва (Enter — залишити): ");
    var title = Console.ReadLine()?.Trim();
    Console.Write("Новий автор (Enter — залишити): ");
    var author = Console.ReadLine()?.Trim();

    repo.Update(id,
        string.IsNullOrEmpty(title) ? null : title,
        string.IsNullOrEmpty(author) ? null : author);
    Console.WriteLine($"Оновлено: {repo.GetById(id)}");
}

void PrintBooks(List<Book> books)
{
    if (books.Count == 0)
    {
        Console.WriteLine("Нічого не знайдено.");
        return;
    }
    foreach (var book in books) Console.WriteLine(book);
    Console.WriteLine($"Всього: {books.Count}");
}

string ReadNonEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(value)) return value;
        Console.WriteLine("Значення не може бути порожнім.");
    }
}

int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var value)) return value;
        Console.WriteLine("Введіть ціле число.");
    }
}
