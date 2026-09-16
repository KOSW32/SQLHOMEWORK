namespace MovieCatalogApp.Models;

// Модель-обгортка для читання даних із подання vw_UserMovies через Dapper
public class UserMovieDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public int? Year { get; set; }
}
