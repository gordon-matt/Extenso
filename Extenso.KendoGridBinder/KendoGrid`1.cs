using Extenso.KendoGridBinder.AutoMapperExtensions;

namespace Extenso.KendoGridBinder;

/// <summary>
/// Applies a Kendo UI grid request to a sequence where the entity and the row type are both <typeparamref name="TModel"/>.
/// </summary>
/// <typeparam name="TModel">The type of each source row and each row returned in the page.</typeparam>
public class KendoGrid<TModel> : KendoGrid<TModel, TModel>
{
    /// <summary>
    /// Filters, sorts, pages, groups, and aggregates <paramref name="source"/> using <paramref name="request"/>.
    /// </summary>
    /// <param name="request">The Kendo request that supplies filter, sort, paging, group, and aggregate values.</param>
    /// <param name="source">The rows to query.</param>
    /// <param name="mappings">Optional map of field names to entity paths. <see langword="null"/> leaves field names unchanged.</param>
    /// <param name="conversion">Optional function that materializes the query. <see langword="null"/> enumerates the query and casts each row to <typeparamref name="TModel"/>.</param>
    /// <param name="includes">Navigation paths added to the dynamic LINQ projection when the request groups or aggregates.</param>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public KendoGrid(
         KendoGridBaseRequest request,
         IEnumerable<TModel> source,
         Dictionary<string, MapExpression<TModel>> mappings = null,
         Func<IQueryable<TModel>, IEnumerable<TModel>> conversion = null,
         IEnumerable<string> includes = null)
        : base(request, source.AsQueryable(), mappings, conversion, includes)
    {
    }

    /// <summary>
    /// Initializes a grid from an already materialized page.
    /// </summary>
    /// <param name="list">The rows for the current page.</param>
    /// <param name="totalCount">The total number of rows that matched before paging.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is <see langword="null"/>.</exception>
    public KendoGrid(IEnumerable<TModel> list, int totalCount)
        : base(list, totalCount)
    {
    }
}