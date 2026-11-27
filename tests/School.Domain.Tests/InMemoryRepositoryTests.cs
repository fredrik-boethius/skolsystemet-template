namespace School.Domain.Tests;

public class InMemoryRepositoryTests
{
    private static Student NewStudent() => new("Anna", "Andersson", new DateOnly(2001, 4, 12));

    [Fact]
    public void GetById_AfterAdd_ReturnsEntity()
    {
        var repository = new InMemoryRepository<Student>();
        var student = NewStudent();

        repository.Add(student);

        Assert.Same(student, repository.GetById(student.Id));
        Assert.Single(repository.GetAll());
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(new InMemoryRepository<Student>().GetById(Guid.NewGuid()));
    }

    [Fact]
    public void Add_SameIdTwice_ThrowsInvalidOperationException()
    {
        var repository = new InMemoryRepository<Student>();
        var student = NewStudent();
        repository.Add(student);

        Assert.Throws<InvalidOperationException>(() => repository.Add(student));
    }

    [Fact]
    public void Remove_ReturnsWhetherEntityExisted()
    {
        var repository = new InMemoryRepository<Student>();
        var student = NewStudent();
        repository.Add(student);

        Assert.True(repository.Remove(student.Id));
        Assert.False(repository.Remove(student.Id));
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void GetAll_ReturnsSnapshot()
    {
        var repository = new InMemoryRepository<Student>();
        repository.Add(NewStudent());
        var snapshot = repository.GetAll();

        repository.Add(NewStudent());

        Assert.Single(snapshot);
    }

    [Fact]
    public void Add_OtherEntityType_CanBeRetrieved()
    {
        var repository = new InMemoryRepository<SchoolClass>();
        var schoolClass = new SchoolClass(".NET 2026");

        repository.Add(schoolClass);

        Assert.Same(schoolClass, repository.GetById(schoolClass.Id));
    }
}
