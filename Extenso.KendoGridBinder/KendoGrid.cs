using Extenso.KendoGridBinder.AutoMapperExtensions;

namespace Extenso.KendoGridBinder;

/// <summary>
/// Applies a Kendo UI grid request to a sequence of dynamic rows.
/// </summary>
public class KendoGrid : KendoGrid<object>
{
    /// <summary>
    /// Filters, sorts, pages, groups, and aggregates <paramref name="source"/> using <paramref name="request"/>.
    /// </summary>
    /// <param name="request">The Kendo request that supplies filter, sort, paging, group, and aggregate values.</param>
    /// <param name="source">The dynamic rows to query.</param>
    /// <param name="mappings">Optional map of view-model field names to entity paths. <see langword="null"/> leaves field names unchanged.</param>
    /// <param name="conversion">Optional function that materializes the query as dynamic rows. <see langword="null"/> enumerates the query as-is.</param>
    /// <param name="includes">Navigation paths added to the dynamic LINQ projection when the request groups or aggregates.</param>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public KendoGrid(
         KendoGridBaseRequest request,
         IEnumerable<dynamic> source,
         Dictionary<string, MapExpression<dynamic>> mappings = null,
         Func<IQueryable<dynamic>, IEnumerable<dynamic>> conversion = null,
         IEnumerable<string> includes = null
        )
        : base(request, source.AsQueryable(), mappings, conversion, includes)
    {
    }

    /// <summary>
    /// Initializes a grid from an already materialized page of dynamic rows.
    /// </summary>
    /// <param name="list">The rows for the current page.</param>
    /// <param name="totalCount">The total number of rows that matched before paging.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is <see langword="null"/>.</exception>
    public KendoGrid(IEnumerable<dynamic> list, int totalCount)
        : base(list, totalCount)
    {
    }
}