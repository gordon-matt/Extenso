using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace Extenso.Data.Entity;

/// <summary>
/// Translates models, entities, and query expressions between <typeparamref name="TModel"/> and <typeparamref name="TEntity"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type stored by a repository.</typeparam>
/// <typeparam name="TModel">The model type exposed to callers.</typeparam>
public interface IEntityModelMapper<TEntity, TModel>
{
    /// <summary>
    /// Translates an include expression written against a <typeparamref name="TModel"/> query into a function that includes the same data on a <typeparamref name="TEntity"/> query.
    /// </summary>
    /// <param name="includeExpression">The include expression written against the model query.</param>
    /// <returns>A function that applies the translated includes to an entity query.</returns>
    Func<IQueryable<TEntity>, IQueryable<TEntity>> MapInclude(Expression<Func<IQueryable<TModel>, IQueryable<TModel>>> includeExpression);

    /// <summary>
    /// Translates a related-data path from <typeparamref name="TModel"/> to <typeparamref name="TEntity"/>.
    /// </summary>
    /// <typeparam name="TProperty">The type of the related data.</typeparam>
    /// <param name="includeExpression">The path written against the model.</param>
    /// <returns>The same path written against the entity.</returns>
    Expression<Func<TEntity, TProperty>> MapInclude<TProperty>(Expression<Func<TModel, TProperty>> includeExpression);

    /// <summary>
    /// Translates an ordering expression written against a <typeparamref name="TModel"/> query into a function that orders a <typeparamref name="TEntity"/> query.
    /// </summary>
    /// <param name="includeExpression">The ordering expression written against the model query.</param>
    /// <returns>A function that applies the translated ordering to an entity query.</returns>
    Func<IQueryable<TEntity>, IQueryable<TEntity>> MapOrderBy(Expression<Func<IQueryable<TModel>, IQueryable<TModel>>> includeExpression);

    /// <summary>
    /// Translates a filter written against <typeparamref name="TModel"/> into a filter written against <typeparamref name="TEntity"/>.
    /// </summary>
    /// <param name="predicate">The filter written against the model.</param>
    /// <returns>The same filter written against the entity.</returns>
    Expression<Func<TEntity, bool>> MapPredicate(Expression<Func<TModel, bool>> predicate);

    /// <summary>
    /// Translates a projection written against <typeparamref name="TModel"/> into a projection written against <typeparamref name="TEntity"/>.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="projectionExpression">The projection written against the model.</param>
    /// <returns>The same projection written against the entity.</returns>
    Expression<Func<TEntity, TResult>> MapProjection<TResult>(Expression<Func<TModel, TResult>> projectionExpression);

    /// <summary>
    /// Projects an entity query to a model query.
    /// </summary>
    /// <param name="query">The entity query to project.</param>
    /// <returns>A query that yields a <typeparamref name="TModel"/> for each <typeparamref name="TEntity"/>.</returns>
    IQueryable<TModel> MapQuery(IQueryable<TEntity> query);

    /// <summary>
    /// Translates an update expression written against <typeparamref name="TModel"/> into an update expression written against <typeparamref name="TEntity"/>.
    /// </summary>
    /// <param name="updateExpression">The update expression written against the model.</param>
    /// <returns>The same update written against the entity.</returns>
    Expression<Func<TEntity, TEntity>> MapUpdate(Expression<Func<TModel, TModel>> updateExpression);

    /// <summary>
    /// Translates bulk-update property assignments from <typeparamref name="TModel"/> to <typeparamref name="TEntity"/>.
    /// </summary>
    /// <param name="setPropertyCalls">The property assignments written against the model.</param>
    /// <returns>The same assignments written against the entity, for a bulk update that does not load entities.</returns>
    Expression<Action<UpdateSettersBuilder<TEntity>>> MapSetPropertyCalls(
        Expression<Action<UpdateSettersBuilder<TModel>>> setPropertyCalls);

    /// <summary>
    /// Maps <paramref name="model"/> to an entity.
    /// </summary>
    /// <param name="model">The model to convert.</param>
    /// <returns>The entity produced from <paramref name="model"/>.</returns>
    TEntity ToEntity(TModel model);

    /// <summary>
    /// Maps <paramref name="entity"/> to a model.
    /// </summary>
    /// <param name="entity">The entity to convert.</param>
    /// <returns>The model produced from <paramref name="entity"/>.</returns>
    TModel ToModel(TEntity entity);
}
