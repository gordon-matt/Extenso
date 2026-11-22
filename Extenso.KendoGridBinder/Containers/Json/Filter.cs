using System.Runtime.Serialization;

namespace Extenso.KendoGridBinder.Containers.Json;

/// <summary>
/// The JSON shape of one Kendo UI grid filter, including nested filters combined by <see cref="Logic"/>.
/// </summary>
[DataContract]
public class Filter
{
    /// <summary>
    /// Gets or sets the field name this filter compares.
    /// </summary>
    [DataMember(Name = "field")]
    public string Field { get; set; }

    /// <summary>
    /// Gets or sets the Kendo filter operator, such as eq, neq, contains, startswith, endswith, gt, gte, lt, or lte.
    /// </summary>
    [DataMember(Name = "operator")]
    public string Operator { get; set; }

    /// <summary>
    /// Gets or sets the comparison value as text.
    /// </summary>
    [DataMember(Name = "value")]
    public string Value { get; set; }

    /// <summary>
    /// Gets or sets the combinator for <see cref="Filters"/>, such as and or or.
    /// </summary>
    [DataMember(Name = "logic")]
    public string Logic { get; set; }

    /// <summary>
    /// Gets or sets the Kendo ignoreCase flag as text. String comparisons generated from this filter still call ToLower.
    /// </summary>
    [DataMember(Name = "ignoreCase")]
    public string IgnoreCase { get; set; }

    /// <summary>
    /// Gets or sets the nested filters combined by <see cref="Logic"/>.
    /// </summary>
    [DataMember(Name = "filters")]
    public List<Filter> Filters { get; set; }
}