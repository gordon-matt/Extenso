using System.Linq.Expressions;
using Extenso.Collections.Generic;

namespace Extenso.Data.Entity;

/// <summary>
/// Queries <typeparamref name="TModel"/> values mapped from stored <typeparamref name="TEntity"/> values.
/// </summary>
/// <typeparam name="TModel">The model type returned to callers.</typeparam>
/// <typeparam name="TEntity">The entity type stored in the database. It must implement <see cref="IEntity"/>.</typeparam>
/// <remarks>
/// <para>Search options, projections, and group expressions are written against <typeparamref name="TEntity"/>. Count and existence predicates are written against <typeparamref name="TModel"/> and mapped onto the entity.</para>
/// <para>Find and stream results that return <typeparamref name="TModel"/> load the entities and then map them. Projection overloads apply the caller's expression in the query and do not call <see cref="IEntityModelMapper{TEntity, TModel}.ToModel"/>.</para>
/// </remarks>
public interface IReadOnlyMappedRepository<TModel, TEntity>
    where TModel : class
    where TEntity : class, IEntity
{
    /// <summary>
    /// Opens a connection for a custom model query, such as a projection that selects a subset of columns.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the connection, or <see langword="null"/> for the defaults.</param>
    /// <returns>An open <see cref="IRepositoryConnection{TModel}"/>.</returns>
    /// <remarks>
    /// Entity Framework repositories create a context for this connection and dispose that context when the connection is disposed.
    /// Include paths are written against <typeparamref name="TModel"/>, translated to entity includes, and the query is projected back to <typeparamref name="TModel"/>.
    /// The query is not tracked.
    /// </remarks>
    IRepositoryConnection<TModel> OpenConnection(ContextOptions options = null);

    /// <summary>
    /// Returns a connection that uses the same <see cref="Microsoft.EntityFrameworkCore.DbContext"/> as <paramref name="connection"/>.
    /// </summary>
    /// <typeparam name="TOther">The item type of the connection to share.</typeparam>
    /// <param name="connection">A connection opened by a compatible mapped repository.</param>
    /// <returns>A connection for <typeparamref name="TModel"/> that uses the shared context.</returns>
    /// <remarks>
    /// Entity Framework repositories accept only a mapped connection they created.
    /// They throw <see cref="NotSupportedException"/> for any other connection.
    /// Disposing the returned connection does not dispose the shared context.
    /// </remarks>
    IRepositoryConnection<TModel> UseConnection<TOther>(IRepositoryConnection<TOther> connection)
        where TOther : class;

    /// <summary>
    /// Asynchronously streams the models mapped from entities that match <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The filter, include, ordering, and paging settings, written against <typeparamref name="TEntity"/>.</param>
    /// <param name="cancellationToken">The token that cancels the asynchronous enumeration. This is separate from <see cref="ContextOptions.CancellationToken"/>.</param>
    /// <returns>An asynchronous stream of mapped models. When <see cref="SearchOptions{TEntity}.PageNumber"/> and <see cref="SearchOptions{TEntity}.PageSize"/> are both greater than zero, the stream yields that page.</returns>
    IAsyncEnumerable<TModel> StreamAsync(
        SearchOptions<TEntity> options,
        CancellationToken cancellationToken = default);

    #region Find

    /// <summary>
    /// Finds the entities that match <paramref name="options"/> and maps them to models.
    /// </summary>
    /// <param name="options">The filter, include, ordering, and paging settings, written against <typeparamref name="TEntity"/>.</param>
    /// <returns>The models for the requested page, including the total number of matching entities before paging. See <see cref="SearchOptions{TEntity}.PageNumber"/> for how the page is chosen.</returns>
    IPagedCollection<TModel> Find(SearchOptions<TEntity> options);

    /// <summary>
    /// Finds the entities that match <paramref name="options"/> and projects each one in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of each projected value.</typeparam>
    /// <param name="options">The filter, include, ordering, and paging settings, written against <typeparamref name="TEntity"/>.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from each entity. It is applied in the query and is not passed through the model mapper.</param>
    /// <returns>The projected values for the requested page, including the total number of projected values before paging.</returns>
    IPagedCollection<TResult> Find<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    /// <summary>
    /// Asynchronously finds the entities that match <paramref name="options"/> and maps them to models.
    /// </summary>
    /// <param name="options">The filter, include, ordering, and paging settings, written against <typeparamref name="TEntity"/>. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <returns>A task whose result is the models for the requested page, including the total number of matching entities before paging.</returns>
    Task<IPagedCollection<TModel>> FindAsync(SearchOptions<TEntity> options);

    /// <summary>
    /// Asynchronously finds the entities that match <paramref name="options"/> and projects each one in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of each projected value.</typeparam>
    /// <param name="options">The filter, include, ordering, and paging settings, written against <typeparamref name="TEntity"/>. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from each entity. It is applied in the query and is not passed through the model mapper.</param>
    /// <returns>A task whose result is the projected values for the requested page, including the total number of projected values before paging.</returns>
    Task<IPagedCollection<TResult>> FindAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    /// <summary>
    /// Finds the entity with the given primary key values and maps it to a model.
    /// </summary>
    /// <param name="keyValues">The primary key values of the entity to find.</param>
    /// <returns>The model mapped from that entity.</returns>
    /// <remarks>When no entity exists, Entity Framework repositories pass a <see langword="null"/> entity to <see cref="IEntityModelMapper{TEntity, TModel}.ToModel"/>.</remarks>
    TModel FindOne(params object[] keyValues);

    /// <summary>
    /// Finds the first entity that matches <paramref name="options"/> and maps it to a model.
    /// </summary>
    /// <param name="options">The filter, include, and ordering settings, written against <typeparamref name="TEntity"/>. Paging is not applied.</param>
    /// <returns>The model mapped from the first matching entity.</returns>
    /// <remarks>When no entity matches, Entity Framework repositories pass a <see langword="null"/> entity to <see cref="IEntityModelMapper{TEntity, TModel}.ToModel"/>.</remarks>
    TModel FindOne(SearchOptions<TEntity> options);

    /// <summary>
    /// Finds the first entity that matches <paramref name="options"/> and projects it in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="options">The filter, include, and ordering settings, written against <typeparamref name="TEntity"/>. Paging is not applied.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from the entity. It is applied in the query and is not passed through the model mapper.</param>
    /// <returns>The projected value of the first match, or the default value of <typeparamref name="TResult"/> when none match.</returns>
    TResult FindOne<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    /// <summary>
    /// Asynchronously finds the entity with the given primary key values and maps it to a model.
    /// </summary>
    /// <param name="keyValues">The primary key values of the entity to find.</param>
    /// <returns>A task whose result is the model mapped from that entity.</returns>
    /// <remarks>When no entity exists, Entity Framework repositories pass a <see langword="null"/> entity to <see cref="IEntityModelMapper{TEntity, TModel}.ToModel"/>.</remarks>
    Task<TModel> FindOneAsync(params object[] keyValues);

    /// <summary>
    /// Asynchronously finds the first entity that matches <paramref name="options"/> and maps it to a model.
    /// </summary>
    /// <param name="options">The filter, include, and ordering settings, written against <typeparamref name="TEntity"/>. Paging is not applied. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <returns>A task whose result is the model mapped from the first matching entity.</returns>
    /// <remarks>When no entity matches, Entity Framework repositories pass a <see langword="null"/> entity to <see cref="IEntityModelMapper{TEntity, TModel}.ToModel"/>.</remarks>
    Task<TModel> FindOneAsync(SearchOptions<TEntity> options);

    /// <summary>
    /// Asynchronously finds the first entity that matches <paramref name="options"/> and projects it in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="options">The filter, include, and ordering settings, written against <typeparamref name="TEntity"/>. Paging is not applied. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from the entity. It is applied in the query and is not passed through the model mapper.</param>
    /// <returns>A task whose result is the projected value of the first match, or the default value of <typeparamref name="TResult"/> when none match.</returns>
    Task<TResult> FindOneAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    #endregion Find

    /// <summary>
    /// Asynchronously groups the entities that match <paramref name="options"/> and projects each group.
    /// </summary>
    /// <typeparam name="TResult">The type of each projected group.</typeparam>
    /// <typeparam name="TKey">The type of the grouping key.</typeparam>
    /// <param name="options">The filter, include, and ordering settings applied before grouping, written against <typeparamref name="TEntity"/>. Paging is applied to the projected groups when <see cref="SearchOptions{TEntity}.PageNumber"/> and <see cref="SearchOptions{TEntity}.PageSize"/> are both greater than zero. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <param name="keySelector">The expression that selects the key for each entity.</param>
    /// <param name="projection">The expression that projects one group of entities to <typeparamref name="TResult"/>. It is not passed through the model mapper.</param>
    /// <returns>A task whose result is the projected groups. When paging is requested, the result contains that page of groups and does not include a total count.</returns>
    Task<IReadOnlyCollection<TResult>> FindGroupedAsync<TResult, TKey>(
        SearchOptions<TEntity> options,
        Expression<Func<TEntity, TKey>> keySelector,
        Expression<Func<IGrouping<TKey, TEntity>, TResult>> projection);

    #region Count

    /// <summary>
    /// Counts the stored entities.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of stored entities.</returns>
    int Count(ContextOptions options = null);

    /// <summary>
    /// Counts the stored entities that match <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test, written against <typeparamref name="TModel"/> and mapped onto <typeparamref name="TEntity"/>.</param>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of stored entities that match <paramref name="predicate"/>.</returns>
    int Count(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the stored entities.
    /// </summary>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of stored entities.</returns>
    Task<int> CountAsync(ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the stored entities that match <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test, written against <typeparamref name="TModel"/> and mapped onto <typeparamref name="TEntity"/>.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of stored entities that match <paramref name="predicate"/>.</returns>
    Task<int> CountAsync(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Counts the stored entities as a <see cref="long"/>.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of stored entities.</returns>
    long LongCount(ContextOptions options = null);

    /// <summary>
    /// Counts the stored entities that match <paramref name="predicate"/> as a <see cref="long"/>.
    /// </summary>
    /// <param name="predicate">The condition to test, written against <typeparamref name="TModel"/> and mapped onto <typeparamref name="TEntity"/>.</param>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of stored entities that match <paramref name="predicate"/>.</returns>
    long LongCount(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the stored entities as a <see cref="long"/>.
    /// </summary>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of stored entities.</returns>
    Task<long> LongCountAsync(ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the stored entities that match <paramref name="predicate"/> as a <see cref="long"/>.
    /// </summary>
    /// <param name="predicate">The condition to test, written against <typeparamref name="TModel"/> and mapped onto <typeparamref name="TEntity"/>.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of stored entities that match <paramref name="predicate"/>.</returns>
    Task<long> LongCountAsync(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    #endregion Count

    #region Exists

    /// <summary>
    /// Determines whether any stored entity matches <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test, written against <typeparamref name="TModel"/> and mapped onto <typeparamref name="TEntity"/>.</param>
    /// <param name="options">The command timeout and transaction for the query, or <see langword="null"/> for the defaults.</param>
    /// <returns><see langword="true"/> when any stored entity matches <paramref name="predicate"/>; otherwise, <see langword="false"/>.</returns>
    bool Exists(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Asynchronously determines whether any stored entity matches <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test, written against <typeparamref name="TModel"/> and mapped onto <typeparamref name="TEntity"/>.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the query. <see cref="ContextOptions.CancellationToken"/> cancels the query. Entity Framework repositories read this argument directly, so it must not be <see langword="null"/>.</param>
    /// <returns>A task whose result is <see langword="true"/> when any stored entity matches <paramref name="predicate"/>; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Passing <see langword="null"/> for <paramref name="options"/> throws <see cref="NullReferenceException"/>.</remarks>
    Task<bool> ExistsAsync(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    #endregion
}
