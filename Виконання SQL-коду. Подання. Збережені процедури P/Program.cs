using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UniversityApp.Data;
using UniversityApp.Repositories;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не знайдено рядок підключення DefaultConnection.");

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer(connectionString);

using var context = new AppDbContext(optionsBuilder.Options);

var groupRepo = new GroupRepository(context);
var studentRepo = new StudentRepository(context);
var teacherRepo = new TeacherRepository(context);
var subjectRepo = new SubjectRepository(context);
var dapperRepo = new DapperRepository(connectionString);

await RunMenuAsync();

async Task RunMenuAsync()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("==== Меню ====");
        Console.WriteLine(" 1  - Групи: список");
        Console.WriteLine(" 2  - Групи: додати");
        Console.WriteLine(" 3  - Групи: оновити");
        Console.WriteLine(" 4  - Групи: видалити");
        Console.WriteLine(" 5  - Студенти: список");
        Console.WriteLine(" 6  - Студенти: додати");
        Console.WriteLine(" 7  - Студенти: оновити");
        Console.WriteLine(" 8  - Студенти: видалити");
        Console.WriteLine(" 9  - Викладачі: список (EF Core)");
        Console.WriteLine("10  - Викладачі: додати (EF Core)");
        Console.WriteLine("11  - Викладачі: оновити");
        Console.WriteLine("12  - Викладачі: видалити");
        Console.WriteLine("13  - Предмети: список");
        Console.WriteLine("14  - Предмети: додати");
        Console.WriteLine("15  - Предмети: оновити");
        Console.WriteLine("16  - Предмети: видалити");
        Console.WriteLine("17  - Прив'язати предмет до викладача");
        Console.WriteLine("18  - Подання: викладач + його предмети (Dapper)");
        Console.WriteLine("19  - Додати викладача через ЗБЕРЕЖЕНУ ПРОЦЕДУРУ (Dapper)");
        Console.WriteLine(" 0  - Вихід");
        Console.Write("Ваш вибір: ");

        var choice = Console.ReadLine();
        Console.WriteLine();

        try
        {
            switch (choice)
            {
                case "1":
                    foreach (var g in await groupRepo.GetAllAsync())
                        Console.WriteLine($"[{g.Id}] {g.Name} (студентів: {g.Students.Count})");
                    break;

                case "2":
                    Console.Write("Назва групи: ");
                    var newGroup = await groupRepo.AddAsync(Console.ReadLine() ?? "");
                    Console.WriteLine($"Додано групу з Id={newGroup.Id}");
                    break;

                case "3":
                    Console.Write("Id групи: ");
                    var gId = int.Parse(Console.ReadLine()!);
                    Console.Write("Нова назва: ");
                    var ok = await groupRepo.UpdateAsync(gId, Console.ReadLine() ?? "");
                    Console.WriteLine(ok ? "Оновлено." : "Групу не знайдено.");
                    break;

                case "4":
                    Console.Write("Id групи: ");
                    var delGId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await groupRepo.DeleteAsync(delGId) ? "Видалено." : "Групу не знайдено.");
                    break;

                case "5":
                    foreach (var s in await studentRepo.GetAllAsync())
                        Console.WriteLine($"[{s.Id}] {s.FullName} — група: {s.Group?.Name}");
                    break;

                case "6":
                    Console.Write("ПІБ студента: ");
                    var sName = Console.ReadLine() ?? "";
                    Console.Write("Id групи: ");
                    var sGroupId = int.Parse(Console.ReadLine()!);
                    var newStudent = await studentRepo.AddAsync(sName, sGroupId);
                    Console.WriteLine($"Додано студента з Id={newStudent.Id}");
                    break;

                case "7":
                    Console.Write("Id студента: ");
                    var stId = int.Parse(Console.ReadLine()!);
                    Console.Write("Нове ПІБ: ");
                    var stName = Console.ReadLine() ?? "";
                    Console.Write("Новий Id групи: ");
                    var stGroupId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await studentRepo.UpdateAsync(stId, stName, stGroupId) ? "Оновлено." : "Студента не знайдено.");
                    break;

                case "8":
                    Console.Write("Id студента: ");
                    var delStId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await studentRepo.DeleteAsync(delStId) ? "Видалено." : "Студента не знайдено.");
                    break;

                case "9":
                    foreach (var t in await teacherRepo.GetAllAsync())
                    {
                        var subjects = string.Join(", ", t.TeacherSubjects.Select(ts => ts.Subject.Name));
                        Console.WriteLine($"[{t.Id}] {t.FullName} — предмети: {(subjects.Length == 0 ? "—" : subjects)}");
                    }
                    break;

                case "10":
                    Console.Write("ПІБ викладача: ");
                    var newTeacher = await teacherRepo.AddAsync(Console.ReadLine() ?? "");
                    Console.WriteLine($"Додано викладача з Id={newTeacher.Id}");
                    break;

                case "11":
                    Console.Write("Id викладача: ");
                    var tId = int.Parse(Console.ReadLine()!);
                    Console.Write("Нове ПІБ: ");
                    Console.WriteLine(await teacherRepo.UpdateAsync(tId, Console.ReadLine() ?? "") ? "Оновлено." : "Викладача не знайдено.");
                    break;

                case "12":
                    Console.Write("Id викладача: ");
                    var delTId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await teacherRepo.DeleteAsync(delTId) ? "Видалено." : "Викладача не знайдено.");
                    break;

                case "13":
                    foreach (var sub in await subjectRepo.GetAllAsync())
                        Console.WriteLine($"[{sub.Id}] {sub.Name}");
                    break;

                case "14":
                    Console.Write("Назва предмету: ");
                    var newSubject = await subjectRepo.AddAsync(Console.ReadLine() ?? "");
                    Console.WriteLine($"Додано предмет з Id={newSubject.Id}");
                    break;

                case "15":
                    Console.Write("Id предмету: ");
                    var subId = int.Parse(Console.ReadLine()!);
                    Console.Write("Нова назва: ");
                    Console.WriteLine(await subjectRepo.UpdateAsync(subId, Console.ReadLine() ?? "") ? "Оновлено." : "Предмет не знайдено.");
                    break;

                case "16":
                    Console.Write("Id предмету: ");
                    var delSubId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await subjectRepo.DeleteAsync(delSubId) ? "Видалено." : "Предмет не знайдено.");
                    break;

                case "17":
                    Console.Write("Id викладача: ");
                    var linkTeacherId = int.Parse(Console.ReadLine()!);
                    Console.Write("Id предмету: ");
                    var linkSubjectId = int.Parse(Console.ReadLine()!);
                    Console.WriteLine(await teacherRepo.AssignSubjectAsync(linkTeacherId, linkSubjectId)
                        ? "Прив'язано."
                        : "Викладача або предмет не знайдено.");
                    break;

                case "18":
                    var view = await dapperRepo.GetTeacherSubjectsAsync();
                    if (view.Count == 0)
                    {
                        Console.WriteLine("Подання порожнє (немає прив'язаних предметів до викладачів).");
                    }
                    foreach (var row in view)
                        Console.WriteLine($"{row.TeacherName} — {row.SubjectName}");
                    break;

                case "19":
                    Console.Write("ПІБ нового викладача: ");
                    var procName = Console.ReadLine() ?? "";
                    var newId = await dapperRepo.AddTeacherAsync(procName);
                    Console.WriteLine($"Викладача додано через sp_AddTeacher, новий Id={newId}");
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
