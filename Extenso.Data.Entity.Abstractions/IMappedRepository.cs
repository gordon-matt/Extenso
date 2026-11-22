using System.Linq.Expressions;
using Extenso.Collections.Generic;
using Microsoft.EntityFrameworkCore.Query;

namespace Extenso.Data.Entity;

/// <summary>
/// Queries, inserts, updates, and deletes stored entities through <typeparamref name="TModel"/> values.
/// </summary>
/// <typeparam name="TModel">The model type accepted from and returned to callers.</typeparam>
/// <typeparam name="TEntity">The entity type stored in the database. It must implement <see cref="IEntity"/>.</typeparam>
/// <remarks>Change predicates and bulk-update assignments are written against <typeparamref name="TModel"/> and mapped onto <typeparamref name="TEntity"/>.</remarks>
public interface IMappedRepository<TModel, TEntity> : IReadOnlyMappedRepository<TModel, TEntity>
    where TModel : class
    where TEntity : class, IEntity
{
    #region Delete

    /// <summary>
    /// Maps <paramref name="model"/> to an entity, deletes that entity, and saves the change.
    /// </summary>
    /// <param name="model">The model to delete.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach the mapped entity when it is detached. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    int Delete(TModel model, ContextOptions options = null);

    /// <summary>
    /// Maps <paramref name="models"/> to entities, deletes those entities, and saves the changes.
    /// </summary>
    /// <param name="models">The models to delete.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach each detached mapped entity. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    int Delete(IEnumerable<TModel> models, ContextOptions options = null);

    /// <summary>
    /// Deletes every stored row that matches <paramref name="predicate"/> without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to delete, written against <typeparamref name="TModel"/>.</param>
    /// <param name="options">The command timeout and transaction for the delete, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows deleted.</returns>
    int Delete(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    /// <summary>
    /// Deletes every stored row for <typeparamref name="TEntity"/> without loading the entities.
    /// </summary>
    /// <param name="options">The command timeout and transaction for the delete, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows deleted.</returns>
    int DeleteAll(ContextOptions options = null);

    /// <summary>
    /// Asynchronously deletes every stored row for <typeparamref name="TEntity"/> without loading the entities.
    /// </summary>
    /// <param name="options">The command timeout, transaction, and cancellation token for the delete, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the delete.</param>
    /// <returns>A task whose result is the number of rows deleted.</returns>
    Task<int> DeleteAllAsync(ContextOptions options = null);

    /// <summary>
    /// Asynchronously maps <paramref name="model"/> to an entity, deletes that entity, and saves the change.
    /// </summary>
    /// <param name="model">The model to delete.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is the number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach the mapped entity when it is detached. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    Task<int> DeleteAsync(TModel model, ContextOptions options = null);

    /// <summary>
    /// Asynchronously maps <paramref name="models"/> to entities, deletes those entities, and saves the changes.
    /// </summary>
    /// <param name="models">The models to delete.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is the number of entries written to the database.</returns>
    /// <remarks>Entity Framework repositories attach each detached mapped entity. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance is marked deleted instead.</remarks>
    Task<int> DeleteAsync(IEnumerable<TModel> models, ContextOptions options = null);

    /// <summary>
    /// Asynchronously deletes every stored row that matches <paramref name="predicate"/> without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to delete, written against <typeparamref name="TModel"/>.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the delete, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the delete.</param>
    /// <returns>A task whose result is the number of rows deleted.</returns>
    Task<int> DeleteAsync(Expression<Func<TModel, bool>> predicate, ContextOptions options = null);

    #endregion Delete

    #region Insert

    /// <summary>
    /// Maps <paramref name="model"/> to an entity, inserts that entity, and maps the saved entity back to a model.
    /// </summary>
    /// <param name="model">The model to insert.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The model mapped from the entity after it has been saved.</returns>
    TModel Insert(TModel model, ContextOptions options = null);

    /// <summary>
    /// Maps <paramref name="models"/> to entities, inserts those entities, and maps the saved entities back to models.
    /// </summary>
    /// <param name="models">The models to insert.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The models mapped from the entities after they have been saved.</returns>
    IEnumerable<TModel> Insert(IEnumerable<TModel> models, ContextOptions options = null);

    /// <summary>
    /// Asynchronously maps <paramref name="model"/> to an entity, inserts that entity, and maps the saved entity back to a model.
    /// </summary>
    /// <param name="model">The model to insert.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the insert, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the insert.</param>
    /// <returns>A task whose result is the model mapped from the entity after it has been saved.</returns>
    Task<TModel> InsertAsync(TModel model, ContextOptions options = null);

    /// <summary>
    /// Asynchronously maps <paramref name="models"/> to entities, inserts those entities, and maps the saved entities back to models.
    /// </summary>
    /// <param name="models">The models to insert.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the insert, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the insert.</param>
    /// <returns>A task whose result is the models mapped from the entities after they have been saved.</returns>
    Task<IEnumerable<TModel>> InsertAsync(IEnumerable<TModel> models, ContextOptions options = null);

    #endregion Insert

    #region Update

    /// <summary>
    /// Maps <paramref name="model"/> to an entity, saves that entity as modified, and maps it back to a model.
    /// </summary>
    /// <param name="model">The model to update.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The model mapped from the entity after it has been saved.</returns>
    /// <remarks>Entity Framework repositories attach the mapped entity when it is detached and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    /// <exception cref="ArgumentNullException">Mapping <paramref name="model"/> produces a <see langword="null"/> entity.</exception>
    TModel Update(TModel model, ContextOptions options = null);

    /// <summary>
    /// Maps <paramref name="models"/> to entities, saves those entities as modified, and maps them back to models.
    /// </summary>
    /// <param name="models">The models to update.</param>
    /// <param name="options">The command timeout and transaction for the save, or <see langword="null"/> for the defaults.</param>
    /// <returns>The models mapped from the entities after they have been saved.</returns>
    /// <remarks>Entity Framework repositories attach each detached mapped entity and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    IEnumerable<TModel> Update(IEnumerable<TModel> models, ContextOptions options = null);

    /// <summary>
    /// Asynchronously maps <paramref name="model"/> to an entity, saves that entity as modified, and maps it back to a model.
    /// </summary>
    /// <param name="model">The model to update.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is the model mapped from the entity after it has been saved.</returns>
    /// <remarks>Entity Framework repositories attach the mapped entity when it is detached and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    /// <exception cref="ArgumentNullException">Mapping <paramref name="model"/> produces a <see langword="null"/> entity.</exception>
    Task<TModel> UpdateAsync(TModel model, ContextOptions options = null);

    /// <summary>
    /// Asynchronously maps <paramref name="models"/> to entities, saves those entities as modified, and maps them back to models.
    /// </summary>
    /// <param name="models">The models to update.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the save, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the save.</param>
    /// <returns>A task whose result is the models mapped from the entities after they have been saved.</returns>
    /// <remarks>Entity Framework repositories attach each detached mapped entity and mark it modified. When the context already tracks an entity with the same <see cref="IEntity.KeyValues"/>, that tracked instance receives the new values.</remarks>
    Task<IEnumerable<TModel>> UpdateAsync(IEnumerable<TModel> models, ContextOptions options = null);

    /// <summary>
    /// Updates every stored row by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="setPropertyCalls">The property assignments to apply to each row, written against <typeparamref name="TModel"/>.</param>
    /// <param name="options">The command timeout and transaction for the update, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows updated.</returns>
    int Update(Expression<Action<UpdateSettersBuilder<TModel>>> setPropertyCalls, ContextOptions options = null);

    /// <summary>
    /// Updates every stored row that matches <paramref name="predicate"/> by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to update, written against <typeparamref name="TModel"/>.</param>
    /// <param name="setPropertyCalls">The property assignments to apply to each selected row, written against <typeparamref name="TModel"/>.</param>
    /// <param name="options">The command timeout and transaction for the update, or <see langword="null"/> for the defaults.</param>
    /// <returns>The number of rows updated.</returns>
    int Update(Expression<Func<TModel, bool>> predicate, Expression<Action<UpdateSettersBuilder<TModel>>> setPropertyCalls, ContextOptions options = null);

    /// <summary>
    /// Asynchronously updates every stored row by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="setPropertyCalls">The property assignments to apply to each row, written against <typeparamref name="TModel"/>.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the update, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the update.</param>
    /// <returns>A task whose result is the number of rows updated.</returns>
    Task<int> UpdateAsync(Expression<Action<UpdateSettersBuilder<TModel>>> setPropertyCalls, ContextOptions options = null);

    /// <summary>
    /// Asynchronously updates every stored row that matches <paramref name="predicate"/> by applying <paramref name="setPropertyCalls"/>, without loading the entities.
    /// </summary>
    /// <param name="predicate">The condition that selects the rows to update, written against <typeparamref name="TModel"/>.</param>
    /// <param name="setPropertyCalls">The property assignments to apply to each selected row, written against <typeparamref name="TModel"/>.</param>
    /// <param name="options">The command timeout, transaction, and cancellation token for the update, or <see langword="null"/> for the defaults. <see cref="ContextOptions.CancellationToken"/> cancels the update.</param>
    /// <returns>A task whose result is the number of rows updated.</returns>
    Task<int> UpdateAsync(Expression<Func<TModel, bool>> predicate, Expression<Action<UpdateSettersBuilder<TModel>>> setPropertyCalls, ContextOptions options = null);

    #endregion Update
}
