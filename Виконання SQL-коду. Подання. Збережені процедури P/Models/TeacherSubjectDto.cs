namespace UniversityApp.Models;

// Модель-обгортка для читання даних із подання vw_TeacherSubjects через Dapper
public class TeacherSubjectDto
{
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
}
