namespace School.Domain.Tests;

public class SchoolClassTests
{
    private static Student NewStudent(string first = "Anna") => new(first, "Andersson", new DateOnly(2001, 4, 12));

    [Fact]
    public void AddStudent_NewStudent_AddsAndReturnsTrue()
    {
        var schoolClass = new SchoolClass(".NET 2026");
        var student = NewStudent();

        Assert.True(schoolClass.AddStudent(student));
        Assert.Contains(student, schoolClass.Students);
    }

    [Fact]
    public void AddStudent_SameStudentTwice_ReturnsFalse()
    {
        var schoolClass = new SchoolClass(".NET 2026");
        var student = NewStudent();
        schoolClass.AddStudent(student);

        Assert.False(schoolClass.AddStudent(student));
        Assert.Single(schoolClass.Students);
    }

    [Fact]
    public void Students_CannotBeModifiedFromOutside()
    {
        var schoolClass = new SchoolClass(".NET 2026");

        Assert.False(schoolClass.Students is ICollection<Student> { IsReadOnly: false });
    }

    [Fact]
    public void AddStudent_NewStudent_RaisesStudentAddedOnce()
    {
        var schoolClass = new SchoolClass(".NET 2026");
        var student = NewStudent();
        var raised = new List<StudentAddedEventArgs>();
        schoolClass.StudentAdded += (_, e) => raised.Add(e);

        schoolClass.AddStudent(student);
        schoolClass.AddStudent(student);

        var e = Assert.Single(raised);
        Assert.Same(student, e.Student);
        Assert.Equal(".NET 2026", e.ClassName);
    }

    [Fact]
    public void AddStudent_GraduatedStudent_ThrowsInvalidOperationException()
    {
        var schoolClass = new SchoolClass(".NET 2026");
        var student = NewStudent();
        student.ChangeStatus(StudentStatus.Graduated);

        Assert.Throws<InvalidOperationException>(() => schoolClass.AddStudent(student));
    }

    [Fact]
    public void RemoveStudent_ExistingStudent_RemovesAndReturnsTrue()
    {
        var schoolClass = new SchoolClass(".NET 2026");
        var student = NewStudent();
        schoolClass.AddStudent(student);

        Assert.True(schoolClass.RemoveStudent(student.Id));
        Assert.Empty(schoolClass.Students);
        Assert.False(schoolClass.RemoveStudent(student.Id));
    }
}
