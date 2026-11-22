using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Extenso.Collections;
using Extenso.Collections.Generic;
using Extenso.Reflection;
using LinqKit;
using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// An <see cref="IReadOnlyMappedRepository{TModel, TEntity}"/> that reads entities with Entity Framework Core and maps them to models.
/// </summary>
/// <typeparam name="TModel">The model type returned to callers.</typeparam>
/// <typeparam name="TEntity">The entity type stored in the database. It must implement <see cref="IEntity"/>.</typeparam>
/// <remarks>
/// Each operation creates a <see cref="DbContext"/> from <see cref="IDbContextFactory"/> and disposes that context when the operation completes.
/// <see cref="OpenConnection"/> keeps its context alive until the returned connection is disposed.
/// Queries built from <see cref="SearchOptions{TEntity}"/> are not tracked.
/// </remarks>
public class ReadOnlyMappedEntityFrameworkRepository<TModel, TEntity> : IReadOnlyMappedRepository<TModel, TEntity>, IEntityFrameworkRepository
    where TModel : class
    where TEntity : class, IEntity
{
    /// <summary>
    /// The factory that creates a <see cref="DbContext"/> for each operation.
    /// </summary>
    protected IDbContextFactory contextFactory;
    /// <summary>
    /// The mapper that converts between <typeparamref name="TEntity"/> and <typeparamref name="TModel"/>.
    /// </summary>
    protected readonly IEntityModelMapper<TEntity, TModel> mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReadOnlyMappedEntityFrameworkRepository{TModel, TEntity}"/> class.
    /// </summary>
    /// <param name="contextFactory">The factory that creates a <see cref="DbContext"/> for each operation.</param>
    /// <param name="mapper">The mapper that converts between <typeparamref name="TEntity"/> and <typeparamref name="TModel"/>.</param>
    public ReadOnlyMappedEntityFrameworkRepository(
        IDbContextFactory contextFactory,
        IEntityModelMapper<TEntity, TModel> mapper)
    {
        this.contextFactory = contextFactory;
        this.mapper = mapper;
    }

    #region IReadOnlyMappedRepository<TModel> Members

    /// <inheritdoc/>
    public virtual IRepositoryConnection<TModel> OpenConnection(ContextOptions options = null)
    {
#pragma warning disable DF0010 // Should not be disposed here. Call Dispose() on the IRepositoryConnection instead.
        var context = GetContext(options);
#pragma warning restore DF0010

        return new MappedEntityFrameworkRepositoryConnection<TEntity, TModel>(context, mapper, true);
    }

    /// <inheritdoc/>
    public virtual IRepositoryConnection<TModel> UseConnection<TOther>(IRepositoryConnection<TOther> connection)
        where TOther : class
    {
        if (!connection.GetType().IsAssignableToGenericType(typeof(MappedEntityFrameworkRepositoryConnection<,>)))
        {
            throw new NotSupportedException("The other connection must be of type MappedEntityFrameworkRepositoryConnection<,>");
        }

        var otherConnection = connection as IEntityFrameworkRepositoryConnection<TOther>;
        return new MappedEntityFrameworkRepositoryConnection<TEntity, TModel>(otherConnection.Context, mapper, false);
    }

    /// <inheritdoc/>
    public virtual async IAsyncEnumerable<TModel> StreamAsync(
        SearchOptions<TEntity> options,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var context = GetContext(options);
        var query = ApplyPaging(
            BuildBaseQuery(context, options),
            options);

        await foreach (var entity in query.AsAsyncEnumerable().WithCancellation(cancellationToken))
        {
            yield return mapper.ToModel(entity);
        }
    }

    #region Find

    /// <inheritdoc/>
    public IPagedCollection<TModel> Find(SearchOptions<TEntity> options)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        int totalCount = query.Count();
        query = ApplyPaging(query, options);

        return new PagedList<TModel>(
            query.ToList().Select(mapper.ToModel).ToList(),
            options.PageNumber > 0 ? options.PageNumber - 1 : 1,
            options.PageSize,
            totalCount);
    }

    /// <inheritdoc/>
    public IPagedCollection<TResult> Find<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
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
    public async Task<IPagedCollection<TModel>> FindAsync(SearchOptions<TEntity> options)
    {
        var cancellationToken = options?.CancellationToken ?? default;

        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        int totalCount = await query.CountAsync(cancellationToken);
        query = ApplyPaging(query, options);

        return new PagedList<TModel>(
            (await query.ToListAsync(cancellationToken)).Select(mapper.ToModel).ToList(),
            options.PageNumber > 0 ? options.PageNumber - 1 : 1,
            options.PageSize,
            totalCount);
    }

    /// <inheritdoc/>
    public async Task<IPagedCollection<TResult>> FindAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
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
    public virtual TModel FindOne(params object[] keyValues)
    {
        using var context = GetContext();
        var entity = context.Set<TEntity>().Find(keyValues);
        return mapper.ToModel(entity);
    }

    /// <inheritdoc/>
    public TModel FindOne(SearchOptions<TEntity> options)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        var entity = query.FirstOrDefault();
        return mapper.ToModel(entity);
    }

    /// <inheritdoc/>
    public TResult FindOne<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        var projectedQuery = query.Select(projection);
        return projectedQuery.FirstOrDefault();
    }

    /// <inheritdoc/>
    public virtual async Task<TModel> FindOneAsync(params object[] keyValues)
    {
        using var context = GetContext();
        var entity = await context.Set<TEntity>().FindAsync(keyValues);
        return mapper.ToModel(entity);
    }

    /// <inheritdoc/>
    public async Task<TModel> FindOneAsync(SearchOptions<TEntity> options)
    {
        using var context = GetContext(options);
        var query = BuildBaseQuery(context, options);
        var entity = await query.FirstOrDefaultAsync(options?.CancellationToken ?? default);
        return mapper.ToModel(entity);
    }

    /// <inheritdoc/>
    public async Task<TResult> FindOneAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection)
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
    public virtual int Count(Expression<Func<TModel, bool>> predicate, ContextOptions options = null)
    {
        var mappedPredicate = mapper.MapPredicate(predicate);
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().Count(mappedPredicate);
    }

    /// <inheritdoc/>
    public virtual async Task<int> CountAsync(ContextOptions options = null)
    {
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().CountAsync(options?.CancellationToken ?? default);
    }

    /// <inheritdoc/>
    public virtual async Task<int> CountAsync(Expression<Func<TModel, bool>> predicate, ContextOptions options = null)
    {
        var mappedPredicate = mapper.MapPredicate(predicate);
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().CountAsync(mappedPredicate, options?.CancellationToken ?? default);
    }

    /// <inheritdoc/>
    public virtual long LongCount(ContextOptions options = null)
    {
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().LongCount();
    }

    /// <inheritdoc/>
    public virtual long LongCount(Expression<Func<TModel, bool>> predicate, ContextOptions options = null)
    {
        var mappedPredicate = mapper.MapPredicate(predicate);
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().LongCount(mappedPredicate);
    }

    /// <inheritdoc/>
    public virtual async Task<long> LongCountAsync(ContextOptions options = null)
    {
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().LongCountAsync(options?.CancellationToken ?? default);
    }

    /// <inheritdoc/>
    public virtual async Task<long> LongCountAsync(Expression<Func<TModel, bool>> predicate, ContextOptions options = null)
    {
        var mappedPredicate = mapper.MapPredicate(predicate);
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().LongCountAsync(mappedPredicate, options?.CancellationToken ?? default);
    }

    #endregion Count

    #region Exists

    /// <inheritdoc/>
    public bool Exists(Expression<Func<TModel, bool>> predicate, ContextOptions options = null)
    {
        var mappedPredicate = mapper.MapPredicate(predicate);
        using var context = GetContext(options);
        return context.Set<TEntity>().AsNoTracking().Any(mappedPredicate);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Expression<Func<TModel, bool>> predicate, ContextOptions options = null)
    {
        var mappedPredicate = mapper.MapPredicate(predicate);
        using var context = GetContext(options);
        return await context.Set<TEntity>().AsNoTracking().AnyAsync(mappedPredicate, options.CancellationToken);
    }

    #endregion Exists

    #endregion IReadOnlyMappedRepository<TModel> Members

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

    private IQueryable<TEntity> BuildBaseQuery(DbContext context, SearchOptions<TEntity> options)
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

    private static IQueryable<T> ApplyPaging<T>(IQueryable<T> query, SearchOptions<TEntity> options)
    {
        if (options.PageSize > 0 && options.PageNumber > 0)
        {
            query = query
                .Skip((options.PageNumber - 1) * options.PageSize)
                .Take(options.PageSize);
        }

        return query;
    }

    #region Experimental

    // Mostly works, but there are some issues mapping filtered includes.
    // As such, I've opted to use TEntity instead of TModel for the SearchOptions

    //private IQueryable<TEntity> BuildBaseQuery(DbContext context, SearchOptions<TModel> options)
    //{
    //    var query = context.Set<TEntity>().AsNoTracking();

    //    if (options.TagWithCallSite)
    //    {
    //        query = query.TagWith(options.CallSiteTag);
    //    }

    //    if (!options.Tags.IsNullOrEmpty())
    //    {
    //        foreach (string tag in options.Tags)
    //        {
    //            query = query.TagWith(tag);
    //        }
    //    }

    //    if (options.Include is not null)
    //    {
    //        var mappedInclude = MapInclude(options.Include);
    //        query = mappedInclude(query);

    //        if (options.SplitQuery)
    //        {
    //            query = query.AsSplitQuery();
    //        }
    //    }

    //    if (options.Query is not null)
    //    {
    //        var mappedPredicate = mapper.MapPredicate(options.Query);
    //        query = query.Where(mappedPredicate);
    //    }

    //    if (options.OrderBy is not null)
    //    {
    //        var mappedOrderBy = MapOrderBy(options.OrderBy);
    //        query = mappedOrderBy(query);
    //    }

    //    return query;
    //}

    //private static IQueryable<T> ApplyPaging<T>(IQueryable<T> query, SearchOptions<TModel> options)
    //{
    //    if (options.PageSize > 0 && options.PageNumber > 0)
    //    {
    //        query = query
    //            .Skip((options.PageNumber - 1) * options.PageSize)
    //            .Take(options.PageSize);
    //    }

    //    return query;
    //}

    #endregion Experimental
}