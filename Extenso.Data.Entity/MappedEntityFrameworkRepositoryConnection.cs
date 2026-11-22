using System.Linq.Expressions;
using Extenso.Collections;
using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// An <see cref="IRepositoryConnection{TModel}"/> that queries <typeparamref name="TEntity"/> rows and projects them to <typeparamref name="TModel"/> without change tracking.
/// </summary>
/// <typeparam name="TEntity">The entity type stored in the database.</typeparam>
/// <typeparam name="TModel">The model type the query returns.</typeparam>
/// <remarks>
/// Include paths are written against <typeparamref name="TModel"/> and translated to <typeparamref name="TEntity"/> includes.
/// When this connection owns the context, <see cref="Dispose()"/> disposes it.
/// A connection created to share another connection's context does not dispose that context.
/// </remarks>
public class MappedEntityFrameworkRepositoryConnection<TEntity, TModel> : IEntityFrameworkRepositoryConnection<TModel>
    where TEntity : class
{
    #region Private Members

    private readonly bool isContextOwner;
    private bool disposed;

    private readonly IEntityModelMapper<TEntity, TModel> entityModelMapper;

    #endregion Private Members

    /// <inheritdoc/>
    public DbContext Context { get; }

    #region Constructor / Destructor

    /// <summary>
    /// Initializes a new instance of the <see cref="MappedEntityFrameworkRepositoryConnection{TEntity, TModel}"/> class.
    /// </summary>
    /// <param name="context">The context to query.</param>
    /// <param name="entityModelMapper">The mapper that translates includes and projects entities to models.</param>
    /// <param name="isContextOwner"><see langword="true"/> to dispose <paramref name="context"/> when this connection is disposed; otherwise, <see langword="false"/>.</param>
    public MappedEntityFrameworkRepositoryConnection(
        DbContext context,
        IEntityModelMapper<TEntity, TModel> entityModelMapper,
        bool isContextOwner)
    {
        this.Context = context;
        this.entityModelMapper = entityModelMapper;
        this.isContextOwner = isContextOwner;
    }

    /// <summary>
    /// Finalizes this connection without disposing <see cref="Context"/>.
    /// </summary>
    ~MappedEntityFrameworkRepositoryConnection()
    {
        Dispose(false);
    }

    #endregion Constructor / Destructor

    #region IRepositoryConnection<TEntity> Members

    /// <summary>
    /// Returns a no-tracking query for every model, including each related path.
    /// </summary>
    /// <param name="includePaths">Related paths written against <typeparamref name="TModel"/>. An empty array includes nothing. Each path is translated to a <typeparamref name="TEntity"/> include.</param>
    /// <returns>A query that projects the loaded entities to <typeparamref name="TModel"/>.</returns>
    public virtual IQueryable<TModel> Query(params Expression<Func<TModel, dynamic>>[] includePaths)
    {
        var query = Context.Set<TEntity>().AsNoTracking();

        if (!includePaths.IsNullOrEmpty())
        {
            var mappedIncludes = includePaths.Select(entityModelMapper.MapInclude).ToArray();
            foreach (var mappedInclude in mappedIncludes)
            {
                query = query.Include(mappedInclude);
            }
        }

        return entityModelMapper.MapQuery(query);
    }

    /// <summary>
    /// Returns a no-tracking query for the models that match <paramref name="predicate"/>, including each related path.
    /// </summary>
    /// <param name="predicate">The condition that selects models. It is translated to an entity filter.</param>
    /// <param name="includePaths">Related paths written against <typeparamref name="TModel"/>. An empty array includes nothing. Each path is translated to a <typeparamref name="TEntity"/> include.</param>
    /// <returns>A query that projects the matching entities to <typeparamref name="TModel"/>.</returns>
    public virtual IQueryable<TModel> Query(Expression<Func<TModel, bool>> predicate, params Expression<Func<TModel, dynamic>>[] includePaths)
    {
        var mappedPredicate = entityModelMapper.MapPredicate(predicate);
        var query = Context.Set<TEntity>().AsNoTracking().Where(mappedPredicate);

        if (!includePaths.IsNullOrEmpty())
        {
            var mappedIncludes = includePaths.Select(entityModelMapper.MapInclude).ToArray();
            foreach (var mappedInclude in mappedIncludes)
            {
                query = query.Include(mappedInclude);
            }
        }

        return entityModelMapper.MapQuery(query);
    }

    #endregion IRepositoryConnection<TEntity> Members

    #region IDisposable Members

    /// <summary>
    /// Disposes <see cref="Context"/> when this connection owns it.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes <see cref="Context"/> when this connection owns it and <paramref name="disposing"/> is <see langword="true"/>.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> to dispose <see cref="Context"/>; <see langword="false"/> when called from the finalizer, which leaves <see cref="Context"/> alone.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!isContextOwner)
        {
            return;
        }

        if (disposed)
        {
            return;
        }

        if (disposing)
        {
            Context?.Dispose();
        }

        disposed = true;
    }

    #endregion IDisposable Members
}