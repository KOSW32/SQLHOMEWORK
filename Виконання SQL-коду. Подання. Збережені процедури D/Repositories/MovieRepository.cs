using Microsoft.EntityFrameworkCore;
using MovieCatalogApp.Data;
using MovieCatalogApp.Models;

namespace MovieCatalogApp.Repositories;

public class MovieRepository
{
    private readonly AppDbContext _context;
    public MovieRepository(AppDbContext context) => _context = context;

    public async Task<List<Movie>> GetAllAsync() =>
        await _context.Movies.Include(m => m.AddedByUser).ToListAsync();

    public async Task<Movie?> GetByIdAsync(int id) =>
        await _context.Movies.Include(m => m.AddedByUser).FirstOrDefaultAsync(m => m.Id == id);

    public async Task<Movie> AddAsync(string title, int? year, int addedByUserId)
    {
        var movie = new Movie { Title = title, Year = year, AddedByUserId = addedByUserId };
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return movie;
    }

    public async Task<bool> UpdateAsync(int id, string title, int? year, int addedByUserId)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie is null) return false;

        movie.Title = title;
        movie.Year = year;
        movie.AddedByUserId = addedByUserId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie is null) return false;

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return true;
    }
}
