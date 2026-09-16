using Microsoft.EntityFrameworkCore;
using UniversityApp.Data;
using UniversityApp.Models;

namespace UniversityApp.Repositories;

public class StudentRepository
{
    private readonly AppDbContext _context;
    public StudentRepository(AppDbContext context) => _context = context;

    public async Task<List<Student>> GetAllAsync() =>
        await _context.Students.Include(s => s.Group).ToListAsync();

    public async Task<Student?> GetByIdAsync(int id) =>
        await _context.Students.Include(s => s.Group).FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Student> AddAsync(string fullName, int groupId)
    {
        var student = new Student { FullName = fullName, GroupId = groupId };
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<bool> UpdateAsync(int id, string fullName, int groupId)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null) return false;

        student.FullName = fullName;
        student.GroupId = groupId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null) return false;

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }
}
