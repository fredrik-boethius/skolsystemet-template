namespace School.Domain;

/// <summary>A school class with students.</summary>
/// <remarks>Issue 3. See the acceptance criteria in the issue and the tests in SchoolClassTests.</remarks>
public class SchoolClass : IEntity
{
    public SchoolClass(string name)
    {
        // TODO (issue 3): validate the name and set the properties.
        throw new NotImplementedException();
    }

    public Guid Id { get; }
    public string Name { get; } = "";

    /// <summary>The students in the class. The collection must not be modifiable from outside.</summary>
    public IReadOnlyCollection<Student> Students => throw new NotImplementedException(); // TODO (issue 3)

    /// <summary>Raised when a student has been added to the class.</summary>
    public event EventHandler<StudentAddedEventArgs>? StudentAdded;

    /// <summary>
    /// Adds a student. Returns <c>false</c> if the student is already in the class.
    /// Throws <see cref="InvalidOperationException"/> for a student who has graduated.
    /// </summary>
    public bool AddStudent(Student student)
    {
        // TODO (issue 3): check the student, add it to the class and return true or false.
        // Raise the event once the student has been added. The console listens to it,
        // so no console code is needed here.
        StudentAdded?.Invoke(this, new StudentAddedEventArgs(student, Name));
        throw new NotImplementedException();
    }

    /// <summary>Removes the student with the given id. Returns <c>false</c> if the student was not in the class.</summary>
    public bool RemoveStudent(Guid studentId) => throw new NotImplementedException(); // TODO (issue 3)
}
