using Extenso.KendoGridBinder.Containers;
using Extenso.KendoGridBinder.Containers.Json;
using Extenso.KendoGridBinder.ModelBinder.Mvc;

namespace Extenso.KendoGridBinder;

/// <summary>
/// Holds the paging, filtering, sorting, grouping, and aggregate values from a Kendo UI grid data-source request.
/// </summary>
[Microsoft.AspNetCore.Mvc.ModelBinder(BinderType = typeof(KendoGridMvcModelBinder))]
public abstract class KendoGridBaseRequest
{
    /// <summary>
    /// Gets or sets the maximum number of rows to return after <see cref="Skip"/>.
    /// </summary>
    /// <remarks><see cref="KendoGrid{TEntity, TViewModel}"/> applies this value only when it is greater than zero.</remarks>
    public int? Take { get; set; }
    /// <summary>
    /// Gets or sets the number of filtered rows to skip before returning a page.
    /// </summary>
    /// <remarks><see cref="KendoGrid{TEntity, TViewModel}"/> applies this value only when it is greater than zero.</remarks>
    public int? Skip { get; set; }
    /// <summary>
    /// Gets or sets the 1-based page index supplied by the Kendo data source.
    /// </summary>
    /// <remarks>Paging of a <see cref="KendoGrid{TEntity, TViewModel}"/> uses <see cref="Skip"/> and <see cref="Take"/>.</remarks>
    public int? Page { get; set; }
    /// <summary>
    /// Gets or sets the page size supplied by the Kendo data source.
    /// </summary>
    /// <remarks>Paging of a <see cref="KendoGrid{TEntity, TViewModel}"/> uses <see cref="Skip"/> and <see cref="Take"/>.</remarks>
    public int? PageSize { get; set; }

    /// <summary>
    /// Gets or sets the top-level filter combinator from the request payload, such as and or or.
    /// </summary>
    /// <remarks>Filter expressions are combined with <see cref="Containers.FilterObjectWrapper.Logic"/>.</remarks>
    public string Logic { get; set; }

    /// <summary>
    /// Gets or sets the parsed filter tree that <see cref="KendoGrid{TEntity, TViewModel}"/> turns into a dynamic LINQ where clause.
    /// </summary>
    public FilterObjectWrapper FilterObjectWrapper { get; set; }
    /// <summary>
    /// Gets or sets the sorts to apply, in order. Each direction is passed through to the dynamic LINQ order-by clause.
    /// </summary>
    public IEnumerable<SortObject> SortObjects { get; set; }
    /// <summary>
    /// Gets or sets the grouping levels. When this is set, the grid returns <see cref="KendoGroup"/> rows instead of a flat page.
    /// </summary>
    public IEnumerable<GroupObject> GroupObjects { get; set; }
    /// <summary>
    /// Gets or sets the aggregates to calculate over the filtered rows.
    /// </summary>
    public IEnumerable<AggregateObject> AggregateObjects { get; set; }
}