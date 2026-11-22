using System.Linq.Expressions;
using AutoMapper;
using AutoMapper.Extensions.ExpressionMapping;
using Microsoft.EntityFrameworkCore.Query;

namespace Extenso.Data.Entity.AutoMapper;

/// <summary>
/// An <see cref="IEntityModelMapper{TEntity, TModel}"/> that maps through <see cref="IMapper"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type stored by a repository.</typeparam>
/// <typeparam name="TModel">The model type exposed to callers.</typeparam>
/// <remarks>Configure <see cref="IMapper"/> with maps for both directions, including the expression maps used for predicates, includes, and bulk updates.</remarks>
public class AutoMapperEntityModelMapper<TEntity, TModel> : IEntityModelMapper<TEntity, TModel>
{
    private readonly IMapper mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="AutoMapperEntityModelMapper{TEntity, TModel}"/> class.
    /// </summary>
    /// <param name="mapper">The mapper that converts models, entities, and expressions.</param>
    public AutoMapperEntityModelMapper(IMapper mapper)
    {
        this.mapper = mapper;
    }

    /// <inheritdoc/>
    public Expression<Func<TEntity, TProperty>> MapInclude<TProperty>(Expression<Func<TModel, TProperty>> includeExpression) =>
        mapper.MapExpressionAsInclude<Expression<Func<TEntity, TProperty>>>(includeExpression);

    /// <inheritdoc/>
    public Func<IQueryable<TEntity>, IQueryable<TEntity>> MapInclude(
        Expression<Func<IQueryable<TModel>, IQueryable<TModel>>> includeExpression) =>
        mapper.MapExpressionAsInclude<TModel, TEntity>(includeExpression);

    /// <inheritdoc/>
    public Func<IQueryable<TEntity>, IQueryable<TEntity>> MapOrderBy(
        Expression<Func<IQueryable<TModel>, IQueryable<TModel>>> orderByExpression) =>
        mapper.MapExpressionAsOrderBy<TModel, TEntity>(orderByExpression);

    /// <inheritdoc/>
    public Expression<Func<TEntity, bool>> MapPredicate(Expression<Func<TModel, bool>> predicate) =>
        mapper.MapExpression<Expression<Func<TEntity, bool>>>(predicate);

    /// <inheritdoc/>
    public Expression<Func<TEntity, TResult>> MapProjection<TResult>(
        Expression<Func<TModel, TResult>> projectionExpression) =>
        mapper.MapExpression<Expression<Func<TEntity, TResult>>>(projectionExpression);

    /// <inheritdoc/>
    public IQueryable<TModel> MapQuery(IQueryable<TEntity> query) =>
        mapper.ProjectTo<TModel>(query);

    /// <inheritdoc/>
    public Expression<Func<TEntity, TEntity>> MapUpdate(Expression<Func<TModel, TModel>> updateExpression) =>
        mapper.MapExpression<Expression<Func<TEntity, TEntity>>>(updateExpression);

    /// <inheritdoc/>
    public Expression<Action<UpdateSettersBuilder<TEntity>>> MapSetPropertyCalls(
        Expression<Action<UpdateSettersBuilder<TModel>>> setPropertyCalls) =>
        mapper.MapExpression<Expression<Action<UpdateSettersBuilder<TEntity>>>>(setPropertyCalls);

    /// <inheritdoc/>
    public TEntity ToEntity(TModel model) => mapper.Map<TModel, TEntity>(model);

    /// <inheritdoc/>
    public TModel ToModel(TEntity entity) => mapper.Map<TEntity, TModel>(entity);
}
