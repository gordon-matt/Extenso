using System.Linq.Dynamic.Core;
using Extenso.KendoGridBinder.AutoMapperExtensions;
using Extenso.KendoGridBinder.Containers;
using Extenso.KendoGridBinder.Containers.Json;
using Extenso.KendoGridBinder.Extensions;
using Extenso.KendoGridBinder.Validations;

namespace Extenso.KendoGridBinder;

/// <summary>
/// Applies a Kendo UI grid request to an <see cref="IQueryable{TEntity}"/> and exposes the data-source response.
/// </summary>
/// <typeparam name="TEntity">The entity type being queried.</typeparam>
/// <typeparam name="TViewModel">The row type returned to the grid. This may differ from <typeparamref name="TEntity"/> when a conversion is supplied.</typeparam>
public class KendoGrid<TEntity, TViewModel>
{
    private readonly Func<IQueryable<TEntity>, IEnumerable<TViewModel>> _conversion;
    private readonly Dictionary<string, MapExpression<TEntity>> _mappings;
    private readonly IQueryable<TEntity> _query;

    /// <summary>
    /// Gets or sets the grouped rows. The request constructor assigns a sequence of <see cref="KendoGroup"/> when the request groups rows, and <see langword="null"/> when it does not.
    /// </summary>
    public object Groups { get; set; }
    /// <summary>
    /// Gets or sets the page of view models. The request constructor assigns <see langword="null"/> when the request groups rows.
    /// </summary>
    public IEnumerable<TViewModel> Data { get; set; }
    /// <summary>
    /// Gets or sets the aggregate values for the filtered rows. The request constructor assigns this when the request contains aggregates.
    /// </summary>
    public object Aggregates { get; set; }
    /// <summary>
    /// Gets or sets the number of rows that match the filter, counted before skip and take are applied.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Filters, sorts, pages, groups, and aggregates <paramref name="query"/> using <paramref name="request"/>.
    /// </summary>
    /// <param name="request">The Kendo request. <see cref="KendoGridBaseRequest.FilterObjectWrapper"/> filters the query, <see cref="KendoGridBaseRequest.SortObjects"/> orders it, and <see cref="KendoGridBaseRequest.Skip"/> and <see cref="KendoGridBaseRequest.Take"/> page it.</param>
    /// <param name="query">The source query.</param>
    /// <param name="mappings">Optional map of view-model field names to entity paths used in dynamic LINQ. <see langword="null"/> leaves field names unchanged.</param>
    /// <param name="conversion">Optional function that materializes the paged query as view models. <see langword="null"/> enumerates the query and casts each row to <typeparamref name="TViewModel"/>.</param>
    /// <param name="includes">Navigation paths selected alongside each entity when the request groups or aggregates.</param>
    /// <remarks>
    /// <see cref="Total"/> is the filtered count before paging.
    /// When <see cref="KendoGridBaseRequest.GroupObjects"/> is set, paging is applied to the entity query and the result is assigned to <see cref="Groups"/> with <see cref="Data"/> left <see langword="null"/>.
    /// When no sort is supplied for a flat page, the query is ordered by the first property whose type is a predefined sortable type, such as <see cref="string"/>, a numeric type, <see cref="DateTime"/>, or <see cref="Guid"/>.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> or <paramref name="query"/> is <see langword="null"/>.</exception>
    public KendoGrid(
         KendoGridBaseRequest request,
         IQueryable<TEntity> query,
         Dictionary<string, MapExpression<TEntity>> mappings = null,
         Func<IQueryable<TEntity>, IEnumerable<TViewModel>> conversion = null,
         IEnumerable<string> includes = null)
    {
        Guard.NotNull(request, nameof(request));
        Guard.NotNull(query, nameof(query));

        _mappings = mappings;
        _conversion = conversion;

        IList<string> includesAsList = null;
        if (includes != null)
        {
            includesAsList = includes.ToList();
        }

        var tempQuery = request.FilterObjectWrapper != null ? ApplyFiltering(query, request.FilterObjectWrapper) : query;
        Total = tempQuery.Count();

        if (request.AggregateObjects != null)
        {
            Aggregates = ApplyAggregates(tempQuery, includesAsList, request);
        }

        if (request.GroupObjects != null)
        {
            Groups = ApplyGroupingAndSorting(tempQuery, includesAsList, request);

            _query = null;
            Data = null;
        }
        else
        {
            tempQuery = ApplySorting(tempQuery, request.SortObjects);

            // Paging
            if (request.Skip.HasValue && request.Skip > 0)
            {
                tempQuery = tempQuery.Skip(request.Skip.Value);
            }
            if (request.Take.HasValue && request.Take > 0)
            {
                tempQuery = tempQuery.Take(request.Take.Value);
            }

            _query = tempQuery;

            Data = _conversion?.Invoke(_query).ToList() ?? _query.ToList().OfType<TViewModel>();

            Groups = null;
        }
    }

    /// <summary>
    /// Initializes a grid from an already materialized page, without applying a request.
    /// </summary>
    /// <param name="list">The rows assigned to <see cref="Data"/>.</param>
    /// <param name="totalCount">The value assigned to <see cref="Total"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is <see langword="null"/>.</exception>
    protected KendoGrid(IEnumerable<TViewModel> list, int totalCount)
    {
        Guard.NotNull(list, nameof(list));

        Data = list;
        Total = totalCount;
    }

    /// <summary>
    /// Returns the filtered, sorted, and paged entity query.
    /// </summary>
    /// <returns>
    /// The query after filter, sort, skip, and take, or <see langword="null"/> when the request grouped the rows or this instance was created from a list.
    /// </returns>
    public IQueryable<TEntity> AsQueryable() => _query;

    private IQueryable<TEntity> ApplyFiltering(IQueryable<TEntity> query, FilterObjectWrapper filter)
    {
        string filtering = GetFiltering(filter);
        return filtering != null ? query.Where(filtering) : query;
    }

    private IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, IEnumerable<SortObject> sortObjects)
    {
        string sorting = GetSorting(sortObjects) ?? query.ElementType.FirstSortableProperty();
        return query.OrderBy(sorting);
    }

    private object ApplyAggregates(IQueryable<TEntity> query, IList<string> includes, KendoGridBaseRequest request)
    {
        // In case of average, sum, min or max: convert it to sum(TEntity__.XXX) as sum_XXX
        // In case of count, convert it to count() as count_XXX
        var convertedAggregateObjects = request.AggregateObjects
            .Select(a => a.GetLinqAggregate(MapFieldfromViewModeltoEntity))
            .Distinct()
            .ToList();

        string includesX = string.Empty;
        if (includes != null && includes.Any())
        {
            includesX = ", " + string.Join(", ", includes.Select(i => "it." + i + " as TEntity__" + i.Replace(".", "_")));
        }

        // Execute the Dynamic Linq "Select" to get TEntity__ (and includes if needed). Also add a fake __Key__ property to allow grouping
        // Example : new ("__Key__" as __Key__, it AS TEntity__, it.Company as TEntity__Company, it.Company.MainCompany as TEntity__Company_MainCompany, it.Country as TEntity__Country)
        var selectTEntityQuery = query.Select($"new (\"__Key__\" as __Key__, it AS TEntity__{includesX})");

        // Group by the __Key__ to allow aggregates to be calculated
        var groupByQuery = selectTEntityQuery.GroupBy("__Key__");

        // Execute the Dynamic Linq "Select" to add the aggregates
        // Example : new (new (Sum(TEntity__.Id) as sum__Id, Min(TEntity__.Id) as min__Id, Max(TEntity__.Id) as max__Id, Count() as count__Id, Average(TEntity__.Id) as average__Id) as Aggregates)
        string aggregatesExpression = $"new (new ({string.Join(", ", convertedAggregateObjects)}) as Aggregates)";
        var aggregatesQuery = groupByQuery.Select(aggregatesExpression);

        // Try to get first result, cast to DynamicClass as use helper method to convert this to correct response
        object aggregates = (aggregatesQuery.FirstOrDefault() as DynamicClass).GetAggregatesAsDictionary();

        return aggregates;
    }

    /// <summary>
    /// Groups <paramref name="query"/> by the request's group fields and returns one <see cref="KendoGroup"/> per key.
    /// </summary>
    /// <param name="query">The filtered entity query.</param>
    /// <param name="includes">Navigation paths selected with each entity. <see langword="null"/> selects only the entity.</param>
    /// <param name="request">The request that supplies group fields, sorts, aggregates, skip, and take.</param>
    /// <returns>The groups for the current page. The page is taken from the entity query before the rows are grouped. An empty query returns an empty list.</returns>
    protected IEnumerable<KendoGroup> ApplyGroupingAndSorting(IQueryable<TEntity> query, IList<string> includes, KendoGridBaseRequest request)
    {
        bool hasAggregates = request.GroupObjects.Any(g => g.AggregateObjects.Any());
        string aggregatesExpression = string.Empty;

        if (hasAggregates)
        {
            // In case of sum, min or max: convert it to sum(TEntity__.XXX) as sum_XXX
            // In case of count, convert it to count() as count_XXX
            var convertedAggregateObjects = request.GroupObjects
                .SelectMany(g => g.AggregateObjects)
                .Select(a => a.GetLinqAggregate(MapFieldfromViewModeltoEntity))
                .Distinct()
                .ToList();

            // , new (sum(TEntity__.EmployeeNumber) as sum__Number) as Aggregates
            aggregatesExpression = $", new ({string.Join(", ", convertedAggregateObjects)}) as Aggregates";
        }

        var sort = request.SortObjects?.ToList() ?? [];
        bool hasSortObjects = sort.Any();

        // List[0] = LastName as Last
        var groupByFields = request.GroupObjects.Select(s => $"{MapFieldfromViewModeltoEntity(s.Field)} as {s.Field}").ToList();

        // new (new (LastName as Last) as GroupByFields)
        string groupByExpressionX = $"new (new ({string.Join(",", groupByFields)}) as GroupByFields)";

        // new (Key.GroupByFields, it as Grouping, new (sum(TEntity__.EmployeeNumber) as sum__TEntity___EmployeeNumber) as Aggregates)
        string selectExpressionBeforeOrderByX = $"new (Key.GroupByFields, it as Grouping {aggregatesExpression})";
        string groupSort = string.Join(",", request.GroupObjects.ToList().Select(s => $"{MapFieldfromViewModeltoEntity(s.Field)} {s.Direction}"));

        // Adam Downs moved sort to items vs group
        string orderByFieldsExpression = hasSortObjects ?
            string.Join(",", sort.Select(s => $"{MapFieldfromViewModeltoEntity(s.Field)} {s.Direction}")) :
            MapFieldfromViewModeltoEntity(request.GroupObjects.First().Field);

        // new (GroupByFields, Grouping, Aggregates)
        string selectExpressionAfterOrderByX = $"new (GroupByFields, Grouping{(hasAggregates ? ", Aggregates" : string.Empty)})";

        string includesX = string.Empty;
        if (includes != null && includes.Any())
        {
            includesX = ", " + string.Join(", ", includes.Select(i => "it." + i + " as TEntity__" + i.Replace(".", "_")));
        }

        var limitedQueryOrdered = query.OrderBy(string.Join(",", groupSort, orderByFieldsExpression));
        IQueryable<TEntity> limitedQuery = limitedQueryOrdered;

        // Execute the Dynamic Linq for Paging
        if (request.Skip.HasValue && request.Skip > 0)
        {
            limitedQuery = limitedQueryOrdered.Skip(request.Skip.Value);
        }
        if (request.Take.HasValue && request.Take > 0)
        {
            limitedQuery = limitedQueryOrdered.Take(request.Take.Value);
        }

        // Execute the Dynamic Linq "GroupBy"
        var groupByQuery = limitedQuery.GroupBy(groupByExpressionX, $"new (it AS TEntity__{includesX})");

        // Execute the Dynamic Linq "Select"
        var selectQuery = groupByQuery.Select(selectExpressionBeforeOrderByX);

        // Execute the Dynamic Linq "OrderBy"
        var orderByQuery = selectQuery.OrderBy(string.Join(",", request.GroupObjects.Select(s => $"GroupByFields.{s.Field} {s.Direction}").ToList()));

        // Execute the Dynamic Linq "Select" to get back the TEntity objects
        var tempQuery = orderByQuery.Select(selectExpressionAfterOrderByX, typeof(TEntity));

        // Create a valid List<KendoGroup> object
        var list = new List<KendoGroup>();
        foreach (var item in tempQuery.ToDynamicList<DynamicClass>())
        {
            var grouping = item.GetDynamicPropertyValue<IGrouping<object, object>>("Grouping");
            var groupByDictionary = item.GetDynamicPropertyValue<object>("GroupByFields").ToDictionary();
            object aggregates = item.GetAggregatesAsDictionary();

            Process(request.GroupObjects, groupByDictionary, grouping, aggregates, list);
        }

        return list;
    }

    private void Process(IEnumerable<GroupObject> groupByFields, IDictionary<string, object> values, IEnumerable<object> grouping, object aggregates, List<KendoGroup> kendoGroups)
    {
        var groupObjects = groupByFields as IList<GroupObject> ?? groupByFields.ToList();
        bool isLast = groupObjects.Count == 1;

        var groupObject = groupObjects.First();

        var kendoGroup = new KendoGroup
        {
            field = groupObject.Field,
            aggregates = aggregates,
            value = values[groupObject.Field],
            hasSubgroups = !isLast
        };

        if (isLast)
        {
            var entities = grouping.Select<TEntity>("TEntity__").AsQueryable();

            kendoGroup.items = _conversion != null ? _conversion(entities).ToList() : entities.ToList();
        }
        else
        {
            var newGroupByFields = new List<GroupObject>(groupObjects);
            newGroupByFields.Remove(groupObject);

            var newList = new List<KendoGroup>();
            Process(newGroupByFields.ToArray(), values, grouping, aggregates, newList);
            kendoGroup.items = newList;
        }

        kendoGroups.Add(kendoGroup);
    }

    /// <summary>
    /// Builds a dynamic LINQ order-by clause from <paramref name="sortObjects"/>.
    /// </summary>
    /// <param name="sortObjects">The sorts, in order. Field names are rewritten to entity paths when a map exists.</param>
    /// <returns>The order-by clause, or <see langword="null"/> when <paramref name="sortObjects"/> is <see langword="null"/> or the clause is empty or a single character.</returns>
    protected string GetSorting(IEnumerable<SortObject> sortObjects)
    {
        if (sortObjects == null)
        {
            return null;
        }

        string expression = string.Join(",", sortObjects.Select(s => MapFieldfromViewModeltoEntity(s.Field) + " " + s.Direction));
        return expression.Length > 1 ? expression : null;
    }

    /// <summary>
    /// Builds a dynamic LINQ where clause from <paramref name="filter"/>.
    /// </summary>
    /// <param name="filter">The filter to render. Each field name is replaced with its entity path before the expression is built.</param>
    /// <returns>
    /// The where clause. Pair filters are parenthesized and joined with their own logic token, and the pairs are joined with the wrapper logic token.
    /// Returns the text true when <paramref name="filter"/> contains no comparisons.
    /// </returns>
    protected string GetFiltering(FilterObjectWrapper filter)
    {
        string finalExpression = string.Empty;

        foreach (var filterObject in filter.FilterObjects)
        {
            filterObject.Field1 = MapFieldfromViewModeltoEntity(filterObject.Field1);
            filterObject.Field2 = MapFieldfromViewModeltoEntity(filterObject.Field2);

            if (finalExpression.Length > 0)
            {
                finalExpression += " " + filter.LogicToken + " ";
            }

            if (filterObject.IsConjugate)
            {
                string expression1 = filterObject.GetExpression1<TEntity>();
                string expression2 = filterObject.GetExpression2<TEntity>();
                string combined = $"({expression1} {filterObject.LogicToken} {expression2})";
                finalExpression += combined;
            }
            else
            {
                string expression = filterObject.GetExpression1<TEntity>();
                finalExpression += expression;
            }
        }

        return finalExpression.Length == 0 ? "true" : finalExpression;
    }

    /// <summary>
    /// Rewrites a view-model field name to the entity path stored for it.
    /// </summary>
    /// <param name="field">The view-model field name.</param>
    /// <returns>The mapped entity path, or <paramref name="field"/> when it is <see langword="null"/> or no map contains it.</returns>
    protected string MapFieldfromViewModeltoEntity(string field) => _mappings != null && field != null && _mappings.ContainsKey(field) ? _mappings[field].Path : field;

    /// <summary>
    /// Rewrites an entity path back to the view-model field name that maps to it.
    /// </summary>
    /// <param name="field">The entity path.</param>
    /// <returns>The view-model field name whose path equals <paramref name="field"/>, or <paramref name="field"/> when no map matches. The comparison is case-sensitive.</returns>
    protected string MapFieldfromEntitytoViewModel(string field) => _mappings != null && field != null && _mappings.Any(m => m.Value.Path == field) ? _mappings.First(kvp => kvp.Value.Path == field).Key : field;
}