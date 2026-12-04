# LibraryApp (.NET 8 + SQLite)

- `Library.Core` — модель `Book` і `BookRepository` (SQLite, пакет Microsoft.Data.Sqlite)
- `Library.Console` — Завдання 1: консольний застосунок
- `Library.WinForms` — Завдання 2: візуальний інтерфейс (потрібен Windows)

Обидва застосунки працюють з одним файлом БД:
`%LocalAppData%\LibraryApp\library.db` (створюється автоматично).

## Запуск
    dotnet run --project Library.Console
    dotnet run --project Library.WinForms

Або відкрийте `LibraryApp.sln` у Visual Studio 2022 і оберіть стартовий проєкт.
