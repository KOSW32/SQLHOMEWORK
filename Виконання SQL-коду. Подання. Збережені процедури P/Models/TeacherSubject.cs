namespace UniversityApp.Models;

// Проміжна (junction) таблиця "хто з викладачів яку дисципліну веде" (many-to-many)
public class TeacherSubject
{
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
}
