using Microsoft.EntityFrameworkCore;
using MovieCatalogApp.Data;
using MovieCatalogApp.Models;

namespace MovieCatalogApp.Repositories;

public class UserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context) => _context = context;

    public async Task<List<User>> GetAllAsync() =>
        await _context.Users.Include(u => u.Movies).ToListAsync();

    public async Task<User?> GetByIdAsync(int id) =>
        await _context.Users.Include(u => u.Movies).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User> AddAsync(string userName, string email)
    {
        var user = new User { UserName = userName, Email = email };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> UpdateAsync(int id, string userName, string email)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null) return false;

        user.UserName = userName;
        user.Email = email;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}
