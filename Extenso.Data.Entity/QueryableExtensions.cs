using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// Provides conditional operators for an <see cref="IQueryable{T}"/>.
/// </summary>
public static class QueryableExtensions
{
    extension<T>(IQueryable<T> query) where T : class
    {
        /// <summary>
        /// Includes <paramref name="path"/> when <paramref name="condition"/> is <see langword="true"/>.
        /// </summary>
        /// <typeparam name="TProperty">The type of the related data selected by <paramref name="path"/>.</typeparam>
        /// <param name="path">The related data to include.</param>
        /// <param name="condition"><see langword="true"/> to include <paramref name="path"/>; otherwise, <see langword="false"/>.</param>
        /// <returns>The query with <paramref name="path"/> included when <paramref name="condition"/> is <see langword="true"/>; otherwise, the original query.</returns>
        public IQueryable<T> Include<TProperty>(Expression<Func<T, TProperty>> path, bool condition) =>
            condition ? query.Include(path) : query;

        /// <summary>
        /// Filters the query with <paramref name="predicate"/> when <paramref name="condition"/> is <see langword="true"/>.
        /// </summary>
        /// <param name="predicate">The condition to apply.</param>
        /// <param name="condition"><see langword="true"/> to apply <paramref name="predicate"/>; otherwise, <see langword="false"/>.</param>
        /// <returns>The filtered query when <paramref name="condition"/> is <see langword="true"/>; otherwise, the original query.</returns>
        public IQueryable<T> WhereIf(Expression<Func<T, bool>> predicate, bool condition) =>
            condition ? query.Where(predicate) : query;
    }
}
