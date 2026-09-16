namespace MovieCatalogApp.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? Year { get; set; }

    // Хто додав цей фільм
    public int AddedByUserId { get; set; }
    public User? AddedByUser { get; set; }
}
