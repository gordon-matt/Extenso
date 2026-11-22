using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Extenso.Collections;
using Extenso.Collections.Generic;
using LinqKit;
using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// An <see cref="IReadOnlyRepository{TEntity}"/> that reads entities with Entity Framework Core.
/// </summary>
/// <typeparam name="TEntity">The entity type. It must implement <see cref="IEntity"/>.</typeparam>
/// <remarks>
/// Each operation creates a <see cref="DbContext"/> from <see cref="IDbContextFactory"/> and disposes that context when the operation completes.
/// <see cref="OpenConnection"/> keeps its context alive until the returned connection is disposed.
/// <see cref="ContextOptions.CommandTimeout"/> and <see cref="ContextOptions.Transaction"/> are applied when they are set.
/// Queries built from <see cref="SearchOptions{TEntity}"/> are not tracked.
/// </remarks>
public class ReadOnlyEntityFrameworkRepository<TEntity> : IReadOnlyRepository<TEntity>, IEntityFrameworkRepository
    where TEntity : class, IEntity
{
    #region Non-Public Members

    /// <summary>
    /// The factory that creates a <see cref="DbContext"/> for each operation.
    /// </summary>
    protected IDbContextFactory contextFactory;

    #endregion Non-Public Members

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="ReadOnlyEntityFrameworkRepository{TEntity}"/> class.
    /// </summary>
    /// <param name="contextFactory">The factory that creates a <see cref="DbContext"/> for each operation.</param>
    public ReadOnlyEntityFrameworkRepository(IDbContextFactory contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    #endregion Constructor

    #region IReadOnlyRepository<TEntity> Members

    /// <inheritdoc/>
    public virtual IRepositoryConnection<TEntity> OpenConnection(ContextOptions options = null)
    {
        var context = GetContext(options);
        return new EntityFrameworkRepositoryConnection<TEntity>(context, true);
    }

    /// <inheritdoc/>
    public virtual IRepositoryConnection<TEntity> UseConnection<TOther>(IRepositoryConnection<TOther> connection)
        where TOther : class
    {
        if (connection is not EntityFrameworkRepositoryConnection<TOther>)
        {
            throw new NotSupportedException("The other connection must be of type EntityFrameworkRepositoryConnection<T>");
        }

        var otherConnection = connection as EntityFrameworkRepositoryConnection<TOther>;
        return new EntityFrameworkRepositoryConnection<TEntity>(otherConnection.Context, false);
    }

    /// <inheritdoc/>
    public virtual async IAsyncEnumerable<TEntity> StreamAsync(
        SearchOptions<TEntity> options,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var context = GetContext(options);
        var query = ApplyPaging(
            BuildBaseQuery(context, options),
            options);

        await foreach (var entity in query.AsAsyncEnumerable().WithCancellation(cancellationToken))
        {
            yield return entity;
        }
    }

    #region Find

    /// <inheritdoc/>
    public virtual IPagedCollection<TEntity> Find(SearchOptions<TEntity> options)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        int totalCount = query.Count();
        query = ApplyPaging(query, options);

        return new PagedList<TEntity>(
            query.ToList(),
            options.PageNumber > 0 ? options.PageNumber - 1 : 1,
            options.PageSize,
            totalCount);
    }

    /// <inheritdoc/>
    public virtual IPagedCollection<TResult> Find<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        var projectedQuery = query.Select(projection);

        int totalCount = projectedQuery.Count();
        projectedQuery = ApplyPaging(projectedQuery, options);

        return new PagedList<TResult>(
            projectedQuery.ToList(),
            options.PageNumber > 0 ? options.PageNumber - 1 : 1,
            options.PageSize,
            totalCount);
    }

    /// <inheritdoc/>
    public virtual async Task<IPagedCollection<TEntity>> FindAsync(SearchOptions<TEntity> options)
    {
        var cancellationToken = options?.CancellationToken ?? default;

        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        int totalCount = await query.CountAsync(cancellationToken);
        query = ApplyPaging(query, options);

        return new PagedList<TEntity>(
            await query.ToListAsync(cancellationToken),
            options.PageNumber > 0 ? options.PageNumber - 1 : 1,
            options.PageSize,
            totalCount);
    }

    /// <inheritdoc/>
    public virtual async Task<IPagedCollection<TResult>> FindAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
    {
        var cancellationToken = options?.CancellationToken ?? default;

        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        var projectedQuery = query.Select(projection);

        int totalCount = await projectedQuery.CountAsync(cancellationToken);
        projectedQuery = ApplyPaging(projectedQuery, options);

        return new PagedList<TResult>(
            await projectedQuery.ToListAsync(cancellationToken),
            options.PageNumber > 0 ? options.PageNumber - 1 : 1,
            options.PageSize,
            totalCount);
    }

    /// <inheritdoc/>
    public virtual TEntity FindOne(params object[] keyValues)
    {
        using var context = GetContext();
        return context.Set<TEntity>().Find(keyValues);
    }

    /// <inheritdoc/>
    public virtual TEntity FindOne(SearchOptions<TEntity> options)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        return query.FirstOrDefault();
    }

    /// <inheritdoc/>
    public virtual TResult FindOne<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        var projectedQuery = query.Select(projection);
        return projectedQuery.FirstOrDefault();
    }

    /// <inheritdoc/>
    public virtual async Task<TEntity> FindOneAsync(params object[] keyValues)
    {
        using var context = GetContext();
        return await context.Set<TEntity>().FindAsync(keyValues);
    }

    /// <inheritdoc/>
    public virtual async Task<TEntity> FindOneAsync(SearchOptions<TEntity> options)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        return await query.FirstOrDefaultAsync(options?.CancellationToken ?? default);
    }

    /// <inheritdoc/>
    public virtual async Task<TResult> FindOneAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        var projectedQuery = query.Select(projection);
        return await projectedQuery.FirstOrDefaultAsync(options?.CancellationToken ?? default);
    }

    #endregion Find

    /// <inheritdoc/>
    public virtual async Task<IReadOnlyCollection<TResult>> FindGroupedAsync<TResult, TKey>(
        SearchOptions<TEntity> options,
        Expression<Func<TEntity, TKey>> keySelector,
        Expression<Func<IGrouping<TKey, TEntity>, TResult>> projection)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);

        var groupedQuery = query
            .GroupBy(keySelector)
            .Select(projection);

        groupedQuery = ApplyPaging(groupedQuery, options);

        return await groupedQuery.ToListAsync(options?.CancellationToken ?? default);
    }

    #region Count

    /// <inheritdoc/>
    public virtual int Count(ContextOptions options = null)
    {
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().Count();
    }

    /// <inheritdoc/>
    public virtual int Count(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null)
    {
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().Count(predicate);
    }

    /// <inheritdoc/>
    public virtual async Task<int> CountAsync(ContextOptions options = null)
    {
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().CountAsync(options?.CancellationToken ?? default);
    }

    /// <inheritdoc/>
    public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null)
    {
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().CountAsync(predicate, options?.CancellationToken ?? default);
    }

    /// <inheritdoc/>
    public virtual long LongCount(ContextOptions options = null)
    {
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().LongCount();
    }

    /// <inheritdoc/>
    public virtual long LongCount(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null)
    {
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().LongCount(predicate);
    }

    /// <inheritdoc/>
    public virtual async Task<long> LongCountAsync(ContextOptions options = null)
    {
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().LongCountAsync(options?.CancellationToken ?? default);
    }

    /// <inheritdoc/>
    public virtual async Task<long> LongCountAsync(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null)
    {
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().LongCountAsync(predicate, options?.CancellationToken ?? default);
    }

    #endregion Count

    #region Exists

    /// <inheritdoc/>
    public bool Exists(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null)
    {
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().Any(predicate);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null)
    {
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().AnyAsync(predicate, options?.CancellationToken ?? default);
    }

    #endregion Exists

    #endregion IReadOnlyRepository<TEntity> Members

    #region IEntityFrameworkRepository<TEntity> Members

    /// <inheritdoc/>
    public DbContext GetContext(ContextOptions options = null)
    {
        var context = contextFactory.GetContext();

        if (options is not null)
        {
            if (options.CommandTimeout.HasValue)
            {
                context.Database.SetCommandTimeout(options.CommandTimeout.Value);
            }

            if (options.Transaction is not null)
            {
                context.Database.UseTransaction(options.Transaction);
            }
        }

        return context;
    }

    #endregion IEntityFrameworkRepository<TEntity> Members

    /// <summary>
    /// Builds the no-tracking query described by <paramref name="options"/>, including tags, related data, filters, and ordering.
    /// </summary>
    /// <param name="context">The context to query.</param>
    /// <param name="options">The search options. Paging is not applied here.</param>
    /// <returns>The filtered and ordered query.</returns>
    /// <remarks>
    /// <see cref="SearchOptions{TEntity}.CallSiteTag"/> is added when <see cref="GlobalRepositoryOptions.TagWithCallSite"/> and <see cref="SearchOptions{TEntity}.TagWithCallSite"/> are both <see langword="true"/>.
    /// <see cref="SearchOptions{TEntity}.SplitQuery"/> is applied only after a non-null <see cref="SearchOptions{TEntity}.Include"/>.
    /// <see cref="ApplyMandatoryFilters"/> runs unless <see cref="SearchOptions{TEntity}.IgnoreMandatoryFilters"/> is <see langword="true"/>.
    /// </remarks>
    protected IQueryable<TEntity> BuildBaseQuery(DbContext context, SearchOptions<TEntity> options)
    {
        var query = context.Set<TEntity>().AsNoTracking();

        if (GlobalRepositoryOptions.TagWithCallSite && options.TagWithCallSite)
        {
            query = query.TagWith(options.CallSiteTag);
        }

        if (!options.Tags.IsNullOrEmpty())
        {
            foreach (string tag in options.Tags)
            {
                query = query.TagWith(tag);
            }
        }

        if (options.Include is not null)
        {
            query = options.Include.Compile()(query);

            if (options.SplitQuery)
            {
                query = query.AsSplitQuery();
            }
        }

        var predicate = PredicateBuilder.New<TEntity>(true);

        if (options.Query is not null)
        {
            predicate = predicate.And(options.Query);
        }

        if (!options.IgnoreMandatoryFilters)
        {
            predicate = ApplyMandatoryFilters(predicate, options.MandatoryFilters);
        }

        query = query.Where(predicate);

        if (options.OrderBy is not null)
        {
            query = options.OrderBy.Compile()(query);
        }

        return query;
    }

    /// <summary>
    /// Adds filters that every query for this repository must include.
    /// </summary>
    /// <param name="predicate">The filter already built from <see cref="SearchOptions{TEntity}.Query"/>, or a match-all filter when that query is <see langword="null"/>.</param>
    /// <param name="filters">The values from <see cref="SearchOptions{TEntity}.MandatoryFilters"/>.</param>
    /// <returns><paramref name="predicate"/> unchanged. A derived repository overrides this method to combine <paramref name="filters"/> into the filter.</returns>
    protected virtual Expression<Func<TEntity, bool>> ApplyMandatoryFilters(Expression<Func<TEntity, bool>> predicate, IDictionary<string, object> filters) => predicate;

    /// <summary>
    /// Limits <paramref name="query"/> to the requested page when both the page number and the page size are greater than zero.
    /// </summary>
    /// <typeparam name="T">The type of the items in <paramref name="query"/>.</typeparam>
    /// <param name="query">The query to page.</param>
    /// <param name="options">The page number and page size. See <see cref="SearchOptions{TEntity}.PageNumber"/>.</param>
    /// <returns><paramref name="query"/> limited to that page, or <paramref name="query"/> unchanged when paging is not requested.</returns>
    protected static IQueryable<T> ApplyPaging<T>(IQueryable<T> query, SearchOptions<TEntity> options)
    {
        if (options.PageSize > 0 && options.PageNumber > 0)
        {
            query = query
                .Skip((options.PageNumber - 1) * options.PageSize)
                .Take(options.PageSize);
        }

        return query;
    }
}