namespace UniversityApp.Models;

public class Teacher
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;

    public List<TeacherSubject> TeacherSubjects { get; set; } = new();
}
