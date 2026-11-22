using Extenso.KendoGridBinder.Containers;
using Newtonsoft.Json;

namespace Extenso.KendoGridBinder;

/// <summary>
/// A Kendo UI grid filter descriptor, including a nested filter list combined by <see cref="Logic"/>.
/// </summary>
[JsonObject(MemberSerialization.OptIn)]
public class KendoGridFilter
{
    /// <summary>
    /// Gets or sets the combinator for <see cref="Filters"/>, such as and or or.
    /// </summary>
    [JsonProperty(PropertyName = "logic")]
    public string Logic { get; set; }

    /// <summary>
    /// Gets or sets the field name this filter compares.
    /// </summary>
    [JsonProperty(PropertyName = "field")]
    public string Field { get; set; }

    /// <summary>
    /// Gets or sets the Kendo filter operator, such as eq, neq, contains, startswith, endswith, gt, gte, lt, or lte.
    /// </summary>
    [JsonProperty(PropertyName = "operator")]
    public string Operator { get; set; }

    /// <summary>
    /// Gets or sets the comparison value as text.
    /// </summary>
    [JsonProperty(PropertyName = "value")]
    public string Value { get; set; }

    /// <summary>
    /// Gets or sets the nested filters combined by <see cref="Logic"/>.
    /// </summary>
    [JsonProperty(PropertyName = "filters")]
    public List<KendoGridFilter> Filters { get; set; }

    /// <summary>
    /// Converts this filter into the wrapper consumed by <see cref="KendoGrid{TEntity, TViewModel}"/>.
    /// </summary>
    /// <returns>
    /// A <see cref="FilterObjectWrapper"/> whose logic is <see cref="Logic"/>.
    /// A nested filter with exactly two children becomes one pair of comparisons; every other filter contributes its own field, operator, and value.
    /// </returns>
    /// <remarks><see cref="Filters"/> is enumerated and must not be <see langword="null"/>. Ignore-case flags are not copied.</remarks>
    public FilterObjectWrapper ToFilterObjectWrapper()
    {
        var filters = new List<FilterObject>();
        foreach (var filter in Filters)
        {
            FilterObject filterObject;
            if (filter.Filters != null && filter.Filters.Count == 2)
            {
                var firstFilter = filter.Filters.First();
                var lastFilter = filter.Filters.Last();
                filterObject = new FilterObject
                {
                    Field1 = firstFilter.Field,
                    Operator1 = firstFilter.Operator,
                    Value1 = firstFilter.Value,

                    Logic = filter.Logic,

                    Field2 = lastFilter.Field,
                    Operator2 = lastFilter.Operator,
                    Value2 = lastFilter.Value
                };
            }
            else
            {
                filterObject = new FilterObject
                {
                    Field1 = filter.Field,
                    Operator1 = filter.Operator,
                    Value1 = filter.Value,
                };
            }

            filters.Add(filterObject);
        }

        return new FilterObjectWrapper { Logic = Logic, FilterObjects = filters };
    }
}