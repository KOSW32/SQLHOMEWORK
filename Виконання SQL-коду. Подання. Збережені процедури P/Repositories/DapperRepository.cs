using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using UniversityApp.Models;

namespace UniversityApp.Repositories;

// Тут навмисно НЕ використовується EF Core — читання подання і виклик
// збереженої процедури зроблено через Dapper, як цього вимагає завдання.
public class DapperRepository
{
    private readonly string _connectionString;
    public DapperRepository(string connectionString) => _connectionString = connectionString;

    // Пункт 2: подання vw_TeacherSubjects — ім'я викладача + предмети
    public async Task<List<TeacherSubjectDto>> GetTeacherSubjectsAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        var rows = await connection.QueryAsync<TeacherSubjectDto>(
            "SELECT TeacherId, TeacherName, SubjectId, SubjectName FROM dbo.vw_TeacherSubjects");
        return rows.ToList();
    }

    // Пункт 3: виклик sp_AddTeacher через Dapper
    public async Task<int> AddTeacherAsync(string fullName)
    {
        using var connection = new SqlConnection(_connectionString);
        var newId = await connection.QuerySingleAsync<int>(
            "dbo.sp_AddTeacher",
            new { FullName = fullName },
            commandType: CommandType.StoredProcedure);
        return newId;
    }
}
