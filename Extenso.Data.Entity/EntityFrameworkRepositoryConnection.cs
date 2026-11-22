using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// An <see cref="IRepositoryConnection{TEntity}"/> that queries one <see cref="DbContext"/> without change tracking.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <remarks>
/// When this connection owns the context, <see cref="Dispose()"/> disposes it.
/// A connection created to share another connection's context does not dispose that context.
/// </remarks>
public class EntityFrameworkRepositoryConnection<TEntity> : IEntityFrameworkRepositoryConnection<TEntity>
    where TEntity : class
{
    #region Private Members

    private readonly bool isContextOwner;
    private bool disposed;

    #endregion Private Members

    /// <inheritdoc/>
    public DbContext Context { get; }

    #region Constructor / Destructor

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityFrameworkRepositoryConnection{TEntity}"/> class.
    /// </summary>
    /// <param name="context">The context to query.</param>
    /// <param name="isContextOwner"><see langword="true"/> to dispose <paramref name="context"/> when this connection is disposed; otherwise, <see langword="false"/>.</param>
    public EntityFrameworkRepositoryConnection(DbContext context, bool isContextOwner)
    {
        this.Context = context;
        this.isContextOwner = isContextOwner;
    }

    /// <summary>
    /// Finalizes this connection without disposing <see cref="Context"/>.
    /// </summary>
    ~EntityFrameworkRepositoryConnection()
    {
        Dispose(false);
    }

    #endregion Constructor / Destructor

    #region IRepositoryConnection<TEntity> Members

    /// <inheritdoc/>
    public virtual IQueryable<TEntity> Query(params Expression<Func<TEntity, dynamic>>[] includePaths)
    {
        var query = Context.Set<TEntity>().AsNoTracking();

        foreach (var path in includePaths)
        {
            query = query.Include(path);
        }

        return query;
    }

    /// <inheritdoc/>
    public virtual IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, dynamic>>[] includePaths)
    {
        var query = Context.Set<TEntity>().AsNoTracking().Where(predicate);

        foreach (var path in includePaths)
        {
            query = query.Include(path);
        }

        return query;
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