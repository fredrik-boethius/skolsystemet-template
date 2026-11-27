namespace School.Domain;

/// <summary>
/// Contract for storing and retrieving entities. The console app, the API (L04) and
/// the database storage (L03) all use the same contract.
/// </summary>
public interface IRepository<T> where T : IEntity
{
    /// <summary>All entities. The list is a copy and is not affected by later changes.</summary>
    IReadOnlyList<T> GetAll();

    /// <summary>The entity with the given id, or <c>null</c> if it does not exist.</summary>
    T? GetById(Guid id);

    /// <summary>Adds an entity. Throws <see cref="InvalidOperationException"/> if the id already exists.</summary>
    void Add(T item);

    /// <summary>Removes the entity with the given id. Returns <c>false</c> if it did not exist.</summary>
    bool Remove(Guid id);
}
