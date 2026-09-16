using Microsoft.EntityFrameworkCore;
using UniversityApp.Data;
using UniversityApp.Models;

namespace UniversityApp.Repositories;

public class GroupRepository
{
    private readonly AppDbContext _context;
    public GroupRepository(AppDbContext context) => _context = context;

    public async Task<List<Group>> GetAllAsync() =>
        await _context.Groups.Include(g => g.Students).ToListAsync();

    public async Task<Group?> GetByIdAsync(int id) =>
        await _context.Groups.Include(g => g.Students).FirstOrDefaultAsync(g => g.Id == id);

    public async Task<Group> AddAsync(string name)
    {
        var group = new Group { Name = name };
        _context.Groups.Add(group);
        await _context.SaveChangesAsync();
        return group;
    }

    public async Task<bool> UpdateAsync(int id, string newName)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group is null) return false;

        group.Name = newName;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group is null) return false;

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();
        return true;
    }
}
