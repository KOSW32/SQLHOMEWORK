# UniversityApp — EF Core + Dapper

Консольний застосунок на .NET 8, що демонструє:

1. **CRUD** для сутностей `Group`, `Student`, `Teacher`, `Subject` — реалізовано через **EF Core** (репозиторії у папці `Repositories/`).
2. **Подання (VIEW)** `dbo.vw_TeacherSubjects` — ім'я викладача + предмети, які він викладає. Читається через **Dapper**.
3. **Збережена процедура** `dbo.sp_AddTeacher` — додає викладача. Викликається через **Dapper**.

## Структура

```
UniversityApp/
 ├─ Models/            — сутності Group, Student, Teacher, Subject, TeacherSubject (M:N), DTO для подання
 ├─ Data/
 │   ├─ AppDbContext.cs   — EF Core DbContext
 │   └─ DbSetup.sql       — SQL-скрипт (VIEW + PROCEDURE)
 ├─ Repositories/
 │   ├─ GroupRepository.cs
 │   ├─ StudentRepository.cs
 │   ├─ TeacherRepository.cs
 │   ├─ SubjectRepository.cs
 │   └─ DapperRepository.cs   — подання + виклик процедури
 ├─ Program.cs           — консольне меню для тестування
 ├─ appsettings.json      — рядок підключення до БД
 └─ UniversityApp.csproj
```

## Схема БД

- `Groups (Id, Name)`
- `Students (Id, FullName, GroupId → Groups)`
- `Teachers (Id, FullName)`
- `Subjects (Id, Name)`
- `TeacherSubjects (TeacherId, SubjectId)` — проміжна таблиця many-to-many "хто яку дисципліну веде"

## Запуск

1. Відкрийте `appsettings.json` і за потреби виправте рядок підключення (`Server=...`).

2. Встановіть інструменти EF Core (якщо ще не встановлені):
   ```bash
   dotnet tool install --global dotnet-ef
   ```

3. Створіть міграцію та застосуйте її (це створить таблиці `Groups`, `Students`, `Teachers`, `Subjects`, `TeacherSubjects`):
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. Виконайте `Data/DbSetup.sql` на базі даних (наприклад через SSMS або Azure Data Studio) — цей скрипт створює подання `vw_TeacherSubjects` і процедуру `sp_AddTeacher`.

5. Запустіть застосунок:
   ```bash
   dotnet run
   ```

## Як перевірити, що все працює

1. Пункт меню **2** → додайте групу (наприклад "ІТ-21").
2. Пункт **6** → додайте студента, вказавши Id щойно створеної групи.
3. Пункт **5** → переконайтесь, що студент з'явився і показує назву групи.
4. Пункт **10** → додайте викладача через EF Core.
5. Пункт **14** → додайте предмет (наприклад "Бази даних").
6. Пункт **17** → прив'яжіть предмет до викладача (вкажіть їх Id).
7. Пункт **18** → перевірте подання: має вивестись рядок `Ім'я викладача — Назва предмету`. Це підтверджує, що **VIEW** працює і читається через Dapper.
8. Пункт **19** → введіть ПІБ нового викладача. Має вивестись `новий Id`. Перевірте пунктом **9**, що викладач з'явився у списку — це підтверджує, що **stored procedure** відпрацювала через Dapper.
9. Спробуйте оновлення (**3, 7, 11, 15**) і видалення (**4, 8, 12, 16**) для кожної сутності, щоб перевірити повний CRUD.
