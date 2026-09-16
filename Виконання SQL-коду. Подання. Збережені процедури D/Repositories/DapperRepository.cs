using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MovieCatalogApp.Models;

namespace MovieCatalogApp.Repositories;

// Читання подання та виклик збереженої процедури — навмисно через Dapper,
// а не EF Core, як цього вимагає завдання.
public class DapperRepository
{
    private readonly string _connectionString;
    public DapperRepository(string connectionString) => _connectionString = connectionString;

    // Пункт 1: подання vw_UserMovies — користувачі + фільми, які вони додали
    public async Task<List<UserMovieDto>> GetUserMoviesAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        var rows = await connection.QueryAsync<UserMovieDto>(
            "SELECT UserId, UserName, MovieId, MovieTitle, Year FROM dbo.vw_UserMovies");
        return rows.ToList();
    }

    // Пункт 2: виклик sp_AddUser через Dapper
    public async Task<int> AddUserAsync(string userName, string email)
    {
        using var connection = new SqlConnection(_connectionString);
        var newId = await connection.QuerySingleAsync<int>(
            "dbo.sp_AddUser",
            new { UserName = userName, Email = email },
            commandType: CommandType.StoredProcedure);
        return newId;
    }
}
