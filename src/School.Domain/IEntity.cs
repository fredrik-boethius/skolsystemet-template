namespace School.Domain;

/// <summary>An entity with a unique id. Used by <see cref="IRepository{T}"/>.</summary>
public interface IEntity
{
    Guid Id { get; }
}
