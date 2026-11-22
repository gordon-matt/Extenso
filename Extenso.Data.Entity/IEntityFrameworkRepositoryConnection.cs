using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// An <see cref="IRepositoryConnection{TEntity}"/> that exposes the <see cref="DbContext"/> it queries.
/// </summary>
/// <typeparam name="TEntity">The type of the items the query returns.</typeparam>
public interface IEntityFrameworkRepositoryConnection<TEntity> : IRepositoryConnection<TEntity>
{
    /// <summary>
    /// Gets the context this connection queries.
    /// </summary>
    DbContext Context { get; }
}
