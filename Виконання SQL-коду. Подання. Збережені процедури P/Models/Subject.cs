namespace UniversityApp.Models;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<TeacherSubject> TeacherSubjects { get; set; } = new();
}
