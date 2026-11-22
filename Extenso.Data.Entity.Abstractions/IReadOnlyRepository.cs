using System.Linq.Expressions;
using Extenso.Collections.Generic;

namespace Extenso.Data.Entity;

/// <summary>
/// Queries entities without inserting, updating, or deleting them.
/// </summary>
/// <typeparam name="TEntity">The entity type this repository queries.</typeparam>
public interface IReadOnlyRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Opens a connection for a custom query, such as a projection that selects a subset of columns.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the connection, or <see langword="null"/> for the defaults.</param>
    /// <returns>An open <see cref="IRepositoryConnection{TEntity}"/>.</returns>
    /// <remarks>
    /// Entity Framework repositories create a context for this connection and dispose that context when the connection is disposed.
    /// The connection's queries are not tracked.
    /// </remarks>
    IRepositoryConnection<TEntity> OpenConnection(ContextOptions options = null);

    /// <summary>
    /// Returns a connection that uses the same <see cref="Microsoft.EntityFrameworkCore.DbContext"/> as <paramref name="connection"/>.
    /// </summary>
    /// <typeparam name="TOther">The item type of the connection to share.</typeparam>
    /// <param name="connection">A connection opened by a compatible repository.</param>
    /// <returns>A connection for <typeparamref name="TEntity"/> that uses the shared context.</returns>
    /// <remarks>
    /// Entity Framework repositories accept only a connection they created.
    /// They throw <see cref="NotSupportedException"/> for any other connection.
    /// Disposing the returned connection does not dispose the shared context.
    /// </remarks>
    IRepositoryConnection<TEntity> UseConnection<TOther>(IRepositoryConnection<TOther> connection)
        where TOther : class;

    /// <summary>
    /// Asynchronously streams the entities that match <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The filter, include, ordering, and paging settings for the stream.</param>
    /// <param name="cancellationToken">The token that cancels the asynchronous enumeration. This is separate from <see cref="ContextOptions.CancellationToken"/>.</param>
    /// <returns>An asynchronous stream of the matching entities. When <see cref="SearchOptions{TEntity}.PageNumber"/> and <see cref="SearchOptions{TEntity}.PageSize"/> are both greater than zero, the stream yields that page.</returns>
    IAsyncEnumerable<TEntity> StreamAsync(
        SearchOptions<TEntity> options,
        CancellationToken cancellationToken = default);

    #region Find

    /// <summary>
    /// Finds the entities that match <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The filter, include, ordering, and paging settings.</param>
    /// <returns>The matching entities for the requested page, including the total number of matches before paging. See <see cref="SearchOptions{TEntity}.PageNumber"/> for how the page is chosen.</returns>
    IPagedCollection<TEntity> Find(SearchOptions<TEntity> options);

    /// <summary>
    /// Finds the entities that match <paramref name="options"/> and projects each one in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of each projected value.</typeparam>
    /// <param name="options">The filter, include, ordering, and paging settings applied before <paramref name="projection"/>.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from each entity.</param>
    /// <returns>The projected values for the requested page, including the total number of projected values before paging.</returns>
    IPagedCollection<TResult> Find<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    /// <summary>
    /// Asynchronously finds the entities that match <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The filter, include, ordering, and paging settings. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <returns>A task whose result is the matching entities for the requested page, including the total number of matches before paging.</returns>
    Task<IPagedCollection<TEntity>> FindAsync(SearchOptions<TEntity> options);

    /// <summary>
    /// Asynchronously finds the entities that match <paramref name="options"/> and projects each one in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of each projected value.</typeparam>
    /// <param name="options">The filter, include, ordering, and paging settings applied before <paramref name="projection"/>. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from each entity.</param>
    /// <returns>A task whose result is the projected values for the requested page, including the total number of projected values before paging.</returns>
    Task<IPagedCollection<TResult>> FindAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    /// <summary>
    /// Finds the entity with the given primary key values.
    /// </summary>
    /// <param name="keyValues">The primary key values of the entity to find.</param>
    /// <returns>The entity with those key values, or <see langword="null"/> when no such entity exists.</returns>
    TEntity FindOne(params object[] keyValues);

    /// <summary>
    /// Finds the first entity that matches <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The filter, include, and ordering settings. Paging is not applied.</param>
    /// <returns>The first matching entity, or <see langword="null"/> when none match.</returns>
    TEntity FindOne(SearchOptions<TEntity> options);

    /// <summary>
    /// Finds the first entity that matches <paramref name="options"/> and projects it in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="options">The filter, include, and ordering settings. Paging is not applied.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from the entity.</param>
    /// <returns>The projected value of the first match, or the default value of <typeparamref name="TResult"/> when none match.</returns>
    TResult FindOne<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    /// <summary>
    /// Asynchronously finds the entity with the given primary key values.
    /// </summary>
    /// <param name="keyValues">The primary key values of the entity to find.</param>
    /// <returns>A task whose result is the entity with those key values, or <see langword="null"/> when no such entity exists.</returns>
    Task<TEntity> FindOneAsync(params object[] keyValues);

    /// <summary>
    /// Asynchronously finds the first entity that matches <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The filter, include, and ordering settings. Paging is not applied. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <returns>A task whose result is the first matching entity, or <see langword="null"/> when none match.</returns>
    Task<TEntity> FindOneAsync(SearchOptions<TEntity> options);

    /// <summary>
    /// Asynchronously finds the first entity that matches <paramref name="options"/> and projects it in the query.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="options">The filter, include, and ordering settings. Paging is not applied. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <param name="projection">The expression that selects <typeparamref name="TResult"/> from the entity.</param>
    /// <returns>A task whose result is the projected value of the first match, or the default value of <typeparamref name="TResult"/> when none match.</returns>
    Task<TResult> FindOneAsync<TResult>(SearchOptions<TEntity> options, Expression<Func<TEntity, TResult>> projection);

    #endregion Find

    /// <summary>
    /// Asynchronously groups the entities that match <paramref name="options"/> and projects each group.
    /// </summary>
    /// <typeparam name="TResult">The type of each projected group.</typeparam>
    /// <typeparam name="TKey">The type of the grouping key.</typeparam>
    /// <param name="options">The filter, include, and ordering settings applied before grouping. Paging is applied to the projected groups when <see cref="SearchOptions{TEntity}.PageNumber"/> and <see cref="SearchOptions{TEntity}.PageSize"/> are both greater than zero. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <param name="keySelector">The expression that selects the key for each entity.</param>
    /// <param name="projection">The expression that projects one group to <typeparamref name="TResult"/>.</param>
    /// <returns>A task whose result is the projected groups. When paging is requested, the result contains that page of groups and does not include a total count.</returns>
    Task<IReadOnlyCollection<TResult>> FindGroupedAsync<TResult, TKey>(
        SearchOptions<TEntity> options,
        Expression<Func<TEntity, TKey>> keySelector,
        Expression<Func<IGrouping<TKey, TEntity>, TResult>> projection);

    #region Count

    /// <summary>
    /// Counts the entities in the set.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entities.</returns>
    int Count(ContextOptions options = null);

    /// <summary>
    /// Counts the entities that match <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test against each entity.</param>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entities that match <paramref name="predicate"/>.</returns>
    int Count(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the entities in the set.
    /// </summary>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of entities.</returns>
    Task<int> CountAsync(ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the entities that match <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test against each entity.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of entities that match <paramref name="predicate"/>.</returns>
    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Counts the entities in the set as a <see cref="long"/>.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entities.</returns>
    long LongCount(ContextOptions options = null);

    /// <summary>
    /// Counts the entities that match <paramref name="predicate"/> as a <see cref="long"/>.
    /// </summary>
    /// <param name="predicate">The condition to test against each entity.</param>
    /// <param name="options">The command timeout and transaction for the count, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entities that match <paramref name="predicate"/>.</returns>
    long LongCount(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the entities in the set as a <see cref="long"/>.
    /// </summary>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of entities.</returns>
    Task<long> LongCountAsync(ContextOptions options = null);

    /// <summary>
    /// Asynchronously counts the entities that match <paramref name="predicate"/> as a <see cref="long"/>.
    /// </summary>
    /// <param name="predicate">The condition to test against each entity.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the count, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the count.</param>
    /// <returns>A task whose result is the number of entities that match <paramref name="predicate"/>.</returns>
    Task<long> LongCountAsync(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);

    #endregion Count

    /// <summary>
    /// Determines whether any entity matches <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test against each entity.</param>
    /// <param name="options">The command timeout and transaction for the query, or <see langword="null"/> for the defaults.</param>
    /// <returns><see langword="true"/> when any entity matches <paramref name="predicate"/>; otherwise, <see langword="false"/>.</returns>
    bool Exists(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Asynchronously determines whether any entity matches <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">The condition to test against each entity.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the query, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the query.</param>
    /// <returns>A task whose result is <see langword="true"/> when any entity matches <paramref name="predicate"/>; otherwise, <see langword="false"/>.</returns>
    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);
}
