# BoardGames (.NET 8, SQLite)

- `BoardGamesManagement` — Завдання 1: EF Core + Fluent API (створення БД, сідування)
- `BoardGamesAnalitycs` — Завдання 2: Dapper (читає ту саму БД)

БД: `%LocalAppData%\BoardGames\boardgames.db` (на Linux/macOS — `~/.local/share/BoardGames/boardgames.db`).

## Запуск
    dotnet run --project BoardGamesManagement     # пункт 2 — створити/заповнити БД
    dotnet run --project BoardGamesAnalitycs      # аналітика; шлях до БД можна передати першим аргументом
