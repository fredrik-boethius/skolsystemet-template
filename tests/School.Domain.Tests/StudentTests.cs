namespace School.Domain.Tests;

public class StudentTests
{
    private static readonly DateOnly Today = new(2026, 11, 27);

    [Fact]
    public void Constructor_ValidInput_SetsPropertiesAndActiveStatus()
    {
        var student = new Student("Anna", "Andersson", new DateOnly(2001, 4, 12), Today);

        Assert.Equal("Anna Andersson", student.FullName);
        Assert.Equal(new DateOnly(2001, 4, 12), student.DateOfBirth);
        Assert.Equal(StudentStatus.Active, student.Status);
        Assert.NotEqual(Guid.Empty, student.Id);
    }

    [Theory]
    [InlineData("", "Andersson")]
    [InlineData("  ", "Andersson")]
    [InlineData("Anna", "")]
    public void Constructor_EmptyName_ThrowsArgumentException(string first, string last)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Student(first, last, new DateOnly(2001, 4, 12), Today));
    }

    [Fact]
    public void Constructor_DateOfBirthInFuture_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Student("Anna", "Andersson", Today.AddDays(1), Today));
    }

    [Theory]
    [InlineData(2026, 4, 11, 24)]
    [InlineData(2026, 4, 12, 25)]
    [InlineData(2026, 11, 27, 25)]
    public void AgeOn_Date_ReturnsWholeYears(int year, int month, int day, int expected)
    {
        var student = new Student("Anna", "Andersson", new DateOnly(2001, 4, 12), Today);

        Assert.Equal(expected, student.AgeOn(new DateOnly(year, month, day)));
    }

    [Fact]
    public void ChangeStatus_GraduatedToActive_ThrowsInvalidOperationException()
    {
        var student = new Student("Anna", "Andersson", new DateOnly(2001, 4, 12), Today);
        student.ChangeStatus(StudentStatus.Graduated);

        Assert.Throws<InvalidOperationException>(() => student.ChangeStatus(StudentStatus.Active));
    }
}
