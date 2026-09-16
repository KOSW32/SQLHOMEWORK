using Microsoft.EntityFrameworkCore;
using UniversityApp.Data;
using UniversityApp.Models;

namespace UniversityApp.Repositories;

public class TeacherRepository
{
    private readonly AppDbContext _context;
    public TeacherRepository(AppDbContext context) => _context = context;

    public async Task<List<Teacher>> GetAllAsync() =>
        await _context.Teachers
            .Include(t => t.TeacherSubjects)
            .ThenInclude(ts => ts.Subject)
            .ToListAsync();

    public async Task<Teacher?> GetByIdAsync(int id) =>
        await _context.Teachers
            .Include(t => t.TeacherSubjects)
            .ThenInclude(ts => ts.Subject)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Teacher> AddAsync(string fullName)
    {
        var teacher = new Teacher { FullName = fullName };
        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();
        return teacher;
    }

    public async Task<bool> UpdateAsync(int id, string fullName)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher is null) return false;

        teacher.FullName = fullName;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher is null) return false;

        _context.Teachers.Remove(teacher);
        await _context.SaveChangesAsync();
        return true;
    }

    // Прив'язати предмет до викладача (заповнення таблиці TeacherSubjects)
    public async Task<bool> AssignSubjectAsync(int teacherId, int subjectId)
    {
        var teacherExists = await _context.Teachers.AnyAsync(t => t.Id == teacherId);
        var subjectExists = await _context.Subjects.AnyAsync(s => s.Id == subjectId);
        if (!teacherExists || !subjectExists) return false;

        var alreadyLinked = await _context.TeacherSubjects
            .AnyAsync(ts => ts.TeacherId == teacherId && ts.SubjectId == subjectId);
        if (alreadyLinked) return true;

        _context.TeacherSubjects.Add(new TeacherSubject { TeacherId = teacherId, SubjectId = subjectId });
        await _context.SaveChangesAsync();
        return true;
    }
}
