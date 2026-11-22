using System.Linq.Expressions;
using AutoMapper;
using AutoMapper.Extensions.ExpressionMapping;
using Microsoft.EntityFrameworkCore.Query;

namespace Extenso.Data.Entity.AutoMapper;

/// <summary>
/// Provides methods that translate include and ordering expressions from one query type to another.
/// </summary>
public static class Extensions
{
    extension(IMapper mapper)
    {
        /// <summary>
        /// Translates an include expression written against <typeparamref name="TSource"/> into a function that includes the same data on a <typeparamref name="TDest"/> query.
        /// </summary>
        /// <typeparam name="TSource">The type the include expression is written against.</typeparam>
        /// <typeparam name="TDest">The type the resulting include function queries.</typeparam>
        /// <param name="includeFunc">The include expression to translate.</param>
        /// <returns>A compiled function that applies the translated includes.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="includeFunc"/> is <see langword="null"/>.</exception>
        public Func<IQueryable<TDest>, IIncludableQueryable<TDest, object>> MapExpressionAsInclude<TSource, TDest>(
            Expression<Func<IQueryable<TSource>, IQueryable<TSource>>> includeFunc) => includeFunc == null
                ? throw new ArgumentNullException(nameof(includeFunc))
                : mapper.MapExpressionAsInclude<Expression<Func<IQueryable<TDest>, IIncludableQueryable<TDest, object>>>>(includeFunc).Compile();

        /// <summary>
        /// Translates an ordering expression written against <typeparamref name="TSource"/> into a function that orders a <typeparamref name="TDest"/> query.
        /// </summary>
        /// <typeparam name="TSource">The type the ordering expression is written against.</typeparam>
        /// <typeparam name="TDest">The type the resulting ordering function queries.</typeparam>
        /// <param name="orderByFunc">The ordering expression to translate.</param>
        /// <returns>A compiled function that applies the translated ordering.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="orderByFunc"/> is <see langword="null"/>.</exception>
        public Func<IQueryable<TDest>, IOrderedQueryable<TDest>> MapExpressionAsOrderBy<TSource, TDest>(
            Expression<Func<IQueryable<TSource>, IQueryable<TSource>>> orderByFunc) => orderByFunc == null
                ? throw new ArgumentNullException(nameof(orderByFunc))
                : mapper.MapExpression<Expression<Func<IQueryable<TDest>, IOrderedQueryable<TDest>>>>(orderByFunc).Compile();
    }
}
