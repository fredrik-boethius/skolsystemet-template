namespace School.Domain;

/// <summary>Stores entities in memory. Replaced by database storage in L03.</summary>
/// <remarks>Issue 4. See the contract in IRepository&lt;T&gt; and the tests in InMemoryRepositoryTests.</remarks>
public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    public IReadOnlyList<T> GetAll() => throw new NotImplementedException(); // TODO (issue 4)

    public T? GetById(Guid id) => throw new NotImplementedException(); // TODO (issue 4)

    public void Add(T item) => throw new NotImplementedException(); // TODO (issue 4)

    public bool Remove(Guid id) => throw new NotImplementedException(); // TODO (issue 4)
}
