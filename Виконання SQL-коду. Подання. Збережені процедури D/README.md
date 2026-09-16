# MovieCatalogApp — EF Core + Dapper

Консольний застосунок на .NET 8 для домашнього завдання:

1. **Подання (VIEW)** `dbo.vw_UserMovies` — виводить користувачів та фільми, які вони додали. Читається через **Dapper**.
2. **Збережена процедура** `dbo.sp_AddUser` — додає користувача. Викликається через **Dapper**.

CRUD для `User` та `Movie` реалізовано через **EF Core**, щоб було чим наповнити базу перед перевіркою подання.

## Структура

```
MovieCatalogApp/
 ├─ Models/
 │   ├─ User.cs
 │   ├─ Movie.cs           — має AddedByUserId (хто додав фільм)
 │   └─ UserMovieDto.cs    — DTO для читання подання через Dapper
 ├─ Data/
 │   ├─ AppDbContext.cs
 │   └─ DbSetup.sql        — VIEW + PROCEDURE
 ├─ Repositories/
 │   ├─ UserRepository.cs
 │   ├─ MovieRepository.cs
 │   └─ DapperRepository.cs  — подання + виклик процедури
 ├─ Program.cs             — консольне меню для тестування
 ├─ appsettings.json
 └─ MovieCatalogApp.csproj
```

## Схема БД

- `Users (Id, UserName, Email)`
- `Movies (Id, Title, Year, AddedByUserId → Users)`

## Запуск

1. Виправте рядок підключення в `appsettings.json`, якщо потрібно.

2. Встановіть інструменти EF Core (якщо ще не встановлені):
   ```bash
   dotnet tool install --global dotnet-ef
   ```

3. Створіть міграцію та застосуйте її (створить таблиці `Users`, `Movies`):
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. Виконайте `Data/DbSetup.sql` на базі даних (SSMS / Azure Data Studio) — створить подання `vw_UserMovies` і процедуру `sp_AddUser`.

5. Запустіть застосунок:
   ```bash
   dotnet run
   ```

## Як перевірити, що все працює

1. Пункт **2** → додайте користувача (EF Core), наприклад "Олена".
2. Пункт **6** → додайте фільм, вказавши Id щойно створеного користувача.
3. Пункт **5** → переконайтесь, що фільм з'явився і показує, хто його додав.
4. Пункт **9** → перевірте подання: має вивестись рядок `Ім'я користувача — Назва фільму (рік)`. Це підтверджує, що **VIEW** працює і читається через Dapper.
5. Пункт **10** → введіть ім'я й email нового користувача. Має вивестись новий `Id`. Перевірте пунктом **1**, що користувач з'явився у списку — це підтверджує, що **stored procedure** відпрацювала через Dapper.
6. Спробуйте оновлення (**3, 7**) і видалення (**4, 8**), щоб перевірити повний CRUD.
