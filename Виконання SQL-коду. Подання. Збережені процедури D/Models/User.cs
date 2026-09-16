namespace MovieCatalogApp.Models;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<Movie> Movies { get; set; } = new();
}
