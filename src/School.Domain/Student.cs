namespace School.Domain;

/// <summary>A student at the school.</summary>
/// <remarks>Issue 2. See the acceptance criteria in the issue and the tests in StudentTests.</remarks>
public class Student : IEntity
{
    public Student(string firstName, string lastName, DateOnly dateOfBirth)
        : this(firstName, lastName, dateOfBirth, DateOnly.FromDateTime(DateTime.Today))
    {
    }

    /// <summary>Constructor that takes today's date so that the validation can be tested.</summary>
    public Student(string firstName, string lastName, DateOnly dateOfBirth, DateOnly today)
    {
        // TODO (issue 2): validate the input and set the properties.
        throw new NotImplementedException();
    }

    public Guid Id { get; }
    public string FirstName { get; } = "";
    public string LastName { get; } = "";
    public DateOnly DateOfBirth { get; }
    public StudentStatus Status { get; private set; }

    public string FullName => throw new NotImplementedException(); // TODO (issue 2)

    /// <summary>The student's age in whole years on the given date.</summary>
    public int AgeOn(DateOnly date) => throw new NotImplementedException(); // TODO (issue 2)

    /// <summary>Changes the status. A student who has graduated cannot become active again.</summary>
    public void ChangeStatus(StudentStatus newStatus) => throw new NotImplementedException(); // TODO (issue 2)
}
