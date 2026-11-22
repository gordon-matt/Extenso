using System.Linq.Expressions;
using Extenso.Mapping;
using Microsoft.EntityFrameworkCore.Query;

namespace Extenso.Data.Entity;

/// <summary>
/// An <see cref="IEntityModelMapper{TEntity, TModel}"/> that maps through <see cref="ExtensoMapper"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type stored by a repository.</typeparam>
/// <typeparam name="TModel">The model type exposed to callers.</typeparam>
/// <remarks>
/// Register both directions with <see cref="ExtensoMapper"/> before converting instances.
/// Instance mapping throws <see cref="InvalidOperationException"/> when a direction is not registered, and <see cref="ArgumentNullException"/> when the source instance is <see langword="null"/>.
/// </remarks>
public class ExtensoEntityModelMapper<TEntity, TModel> : IEntityModelMapper<TEntity, TModel>
{
    /// <inheritdoc/>
    public Expression<Func<TEntity, TProperty>> MapInclude<TProperty>(Expression<Func<TModel, TProperty>> includeExpression) =>
        ExtensoMapper.MapInclude<TModel, TEntity, TProperty>(includeExpression);

    /// <inheritdoc/>
    public Func<IQueryable<TEntity>, IQueryable<TEntity>> MapInclude(
        Expression<Func<IQueryable<TModel>, IQueryable<TModel>>> includeExpression) =>
        ExtensoMapper.MapInclude<TModel, TEntity>(includeExpression);

    /// <inheritdoc/>
    public Func<IQueryable<TEntity>, IQueryable<TEntity>> MapOrderBy(
        Expression<Func<IQueryable<TModel>, IQueryable<TModel>>> includeExpression) =>
        ExtensoMapper.MapOrderBy<TModel, TEntity>(includeExpression);

    /// <inheritdoc/>
    public Expression<Func<TEntity, bool>> MapPredicate(Expression<Func<TModel, bool>> predicate) =>
        ExtensoMapper.MapPredicate<TModel, TEntity>(predicate);

    /// <inheritdoc/>
    public Expression<Func<TEntity, TResult>> MapProjection<TResult>(
        Expression<Func<TModel, TResult>> projectionExpression) =>
        ExtensoMapper.MapProjection<TModel, TEntity, TResult>(projectionExpression);

    /// <inheritdoc/>
    public IQueryable<TModel> MapQuery(IQueryable<TEntity> query) =>
        ExtensoMapper.MapQuery<TEntity, TModel>(query);

    /// <inheritdoc/>
    public Expression<Func<TEntity, TEntity>> MapUpdate(Expression<Func<TModel, TModel>> updateExpression) =>
        ExtensoMapper.MapUpdate<TModel, TEntity>(updateExpression);

    /// <inheritdoc/>
    public Expression<Action<UpdateSettersBuilder<TEntity>>> MapSetPropertyCalls(
        Expression<Action<UpdateSettersBuilder<TModel>>> setPropertyCalls) =>
        ExtensoMapper.MapSetPropertyCalls<TModel, TEntity>(setPropertyCalls);

    /// <inheritdoc/>
    public TEntity ToEntity(TModel model) => ExtensoMapper.Map<TModel, TEntity>(model);

    /// <inheritdoc/>
    public TModel ToModel(TEntity entity) => ExtensoMapper.Map<TEntity, TModel>(entity);
}
