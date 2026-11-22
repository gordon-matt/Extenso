using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace Extenso.Data.Entity;

/// <summary>
/// Queries, inserts, updates, and deletes entities.
/// </summary>
/// <typeparam name="TEntity">The entity type stored by this repository.</typeparam>
public interface IRepository<TEntity> : IReadOnlyRepository<TEntity>
    where TEntity : class
{
    #region Delete

    /// <summary>
    /// Deletes every stored row for <typeparamref name="TEntity"/> without loading the entities.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the delete, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows deleted.</returns>
    int DeleteAll(ContextOptions options = null);

    /// <summary>
    /// Deletes <paramref name="entity"/> and saves the change.
    /// </summary>
    /// <param name="entity">The entity to delete.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach <paramref name="entity"/> when it is detached. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    int Delete(TEntity entity, ContextOptions options = null);

    /// <summary>
    /// Deletes <paramref name="entities"/> and saves the changes.
    /// </summary>
    /// <param name="entities">The entities to delete.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach each detached entity. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    int Delete(IEnumerable<TEntity> entities, ContextOptions options = null);

    /// <summary>
    /// Deletes every stored row that matches <paramref name="predicate"/> without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to delete.</param>
    /// <param name="options">The command timeout and transaction for the delete, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows deleted.</returns>
    int Delete(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Asynchronously deletes every stored row for <typeparamref name="TEntity"/> without loading the entities.
    /// </summary>
    /// <param name="options">The command timeout, transaction, and cancellation token for the delete, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the delete.</param>
    /// <returns>A task whose result is the number of rows deleted.</returns>
    Task<int> DeleteAllAsync(ContextOptions options = null);

    /// <summary>
    /// Asynchronously deletes <paramref name="entity"/> and saves the change.
    /// </summary>
    /// <param name="entity">The entity to delete.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is the number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach <paramref name="entity"/> when it is detached. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    Task<int> DeleteAsync(TEntity entity, ContextOptions options = null);

    /// <summary>
    /// Asynchronously deletes <paramref name="entities"/> and saves the changes.
    /// </summary>
    /// <param name="entities">The entities to delete.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is the number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach each detached entity. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    Task<int> DeleteAsync(IEnumerable<TEntity> entities, ContextOptions options = null);

    /// <summary>
    /// Asynchronously deletes every stored row that matches <paramref name="predicate"/> without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to delete.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the delete, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the delete.</param>
    /// <returns>A task whose result is the number of rows deleted.</returns>
    Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate, ContextOptions options = null);

    #endregion Delete

    #region Insert

    /// <summary>
    /// Inserts <paramref name="entity"/> and saves the change.
    /// </summary>
    /// <param name="entity">The entity to insert.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns><paramref name="entity"/> after it has been saved. Store-generated values are written onto that instance.</returns>
    TEntity Insert(TEntity entity, ContextOptions options = null);

    /// <summary>
    /// Inserts <paramref name="entities"/> and saves the changes.
    /// </summary>
    /// <param name="entities">The entities to insert.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns><paramref name="entities"/> after they have been saved. Store-generated values are written onto those instances.</returns>
    IEnumerable<TEntity> Insert(IEnumerable<TEntity> entities, ContextOptions options = null);

    /// <summary>
    /// Asynchronously inserts <paramref name="entity"/> and saves the change.
    /// </summary>
    /// <param name="entity">The entity to insert.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the insert, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the insert.</param>
    /// <returns>A task whose result is <paramref name="entity"/> after it has been saved. Store-generated values are written onto that instance.</returns>
    Task<TEntity> InsertAsync(TEntity entity, ContextOptions options = null);

    /// <summary>
    /// Asynchronously inserts <paramref name="entities"/> and saves the changes.
    /// </summary>
    /// <param name="entities">The entities to insert.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the insert, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the insert.</param>
    /// <returns>A task whose result is <paramref name="entities"/> after they have been saved. Store-generated values are written onto those instances.</returns>
    Task<IEnumerable<TEntity>> InsertAsync(IEnumerable<TEntity> entities, ContextOptions options = null);

    #endregion Insert

    #region Update

    /// <summary>
    /// Updates <paramref name="entity"/> and saves the change.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns><paramref name="entity"/> after it has been saved.</returns>
    /// <remarks>Entity Framework repositories attach <paramref name="entity"/> when it is detached and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="entity"/> is <see langword="null"/>.</exception>
    TEntity Update(TEntity entity, ContextOptions options = null);

    /// <summary>
    /// Updates <paramref name="entities"/> and saves the changes.
    /// </summary>
    /// <param name="entities">The entities to update.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns><paramref name="entities"/> after they have been saved.</returns>
    /// <remarks>Entity Framework repositories attach each detached entity and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="entities"/> is <see langword="null"/>.</exception>
    IEnumerable<TEntity> Update(IEnumerable<TEntity> entities, ContextOptions options = null);

    /// <summary>
    /// Asynchronously updates <paramref name="entity"/> and saves the change.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is <paramref name="entity"/> after it has been saved.</returns>
    /// <remarks>Entity Framework repositories attach <paramref name="entity"/> when it is detached and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="entity"/> is <see langword="null"/>.</exception>
    Task<TEntity> UpdateAsync(TEntity entity, ContextOptions options = null);

    /// <summary>
    /// Asynchronously updates <paramref name="entities"/> and saves the changes.
    /// </summary>
    /// <param name="entities">The entities to update.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is <paramref name="entities"/> after they have been saved.</returns>
    /// <remarks>Entity Framework repositories attach each detached entity and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="entities"/> is <see langword="null"/>.</exception>
    Task<IEnumerable<TEntity>> UpdateAsync(IEnumerable<TEntity> entities, ContextOptions options = null);

    /// <summary>
    /// Updates every stored row by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="setPropertyCalls">The property assignments to apply to each row.</param>
    /// <param name="options">The command timeout and transaction for the update, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows updated.</returns>
    int Update(Expression<Action<UpdateSettersBuilder<TEntity>>> setPropertyCalls, ContextOptions options = null);

    /// <summary>
    /// Updates every stored row that matches <paramref name="predicate"/> by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to update.</param>
    /// <param name="setPropertyCalls">The property assignments to apply to each selected row.</param>
    /// <param name="options">The command timeout and transaction for the update, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows updated.</returns>
    int Update(Expression<Func<TEntity, bool>> predicate, Expression<Action<UpdateSettersBuilder<TEntity>>> setPropertyCalls, ContextOptions options = null);

    /// <summary>
    /// Asynchronously updates every stored row by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="setPropertyCalls">The property assignments to apply to each row.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the update, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the update.</param>
    /// <returns>A task whose result is the number of rows updated.</returns>
    Task<int> UpdateAsync(Expression<Action<UpdateSettersBuilder<TEntity>>> setPropertyCalls, ContextOptions options = null);

    /// <summary>
    /// Asynchronously updates every stored row that matches <paramref name="predicate"/> by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to update.</param>
    /// <param name="setPropertyCalls">The property assignments to apply to each selected row.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the update, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the update.</param>
    /// <returns>A task whose result is the number of rows updated.</returns>
    Task<int> UpdateAsync(Expression<Func<TEntity, bool>> predicate, Expression<Action<UpdateSettersBuilder<TEntity>>> setPropertyCalls, ContextOptions options = null);

    #endregion Update
}
