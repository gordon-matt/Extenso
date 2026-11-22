using System.Linq.Expressions;

namespace Extenso.Data.Entity;

/// <summary>
/// A disposable query over one set of items. Repositories use it to share one context across queries.
/// </summary>
/// <typeparam name="TEntity">The type of the items the query returns.</typeparam>
public interface IRepositoryConnection<TEntity> : IDisposable
{
    /// <summary>
    /// Returns a query for every item, including each related path.
    /// </summary>
    /// <param name="includePaths">Expressions that select related data to include. An empty array includes nothing.</param>
    /// <returns>A query for the items in the set.</returns>
    /// <remarks>Entity Framework connections return this query with change tracking disabled.</remarks>
    IQueryable<TEntity> Query(params Expression<Func<TEntity, dynamic>>[] includePaths);

    /// <summary>
    /// Returns a query for the items that match <paramref name="predicate"/>, including each related path.
    /// </summary>
    /// <param name="predicate">The condition that selects items.</param>
    /// <param name="includePaths">Expressions that select related data to include. An empty array includes nothing.</param>
    /// <returns>A query for the matching items.</returns>
    /// <remarks>Entity Framework connections return this query with change tracking disabled.</remarks>
    IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, dynamic>>[] includePaths);
}
