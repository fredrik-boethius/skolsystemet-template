namespace School.Domain;

/// <summary>Data sent with the <see cref="SchoolClass.StudentAdded"/> event.</summary>
public sealed class StudentAddedEventArgs(Student student, string className) : EventArgs
{
    public Student Student { get; } = student;
    public string ClassName { get; } = className;
}
