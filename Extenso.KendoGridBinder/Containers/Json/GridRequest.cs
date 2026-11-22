using System.Runtime.Serialization;

namespace Extenso.KendoGridBinder.Containers.Json;

/// <summary>
/// The JSON body of a Kendo UI grid data-source request: paging, filter logic, and the filter, sort, group, and aggregate descriptors.
/// </summary>
[DataContract]
public class GridRequest
{
    /// <summary>
    /// Gets or sets the maximum number of rows to return after <see cref="Skip"/>.
    /// </summary>
    [DataMember(Name = "take")]
    public int? Take { get; set; }

    /// <summary>
    /// Gets or sets the number of rows to skip.
    /// </summary>
    [DataMember(Name = "skip")]
    public int? Skip { get; set; }

    /// <summary>
    /// Gets or sets the 1-based page index from the Kendo data source.
    /// </summary>
    [DataMember(Name = "page")]
    public int? Page { get; set; }

    /// <summary>
    /// Gets or sets the page size. The JSON member name is pagesize.
    /// </summary>
    [DataMember(Name = "pagesize")]
    public int? PageSize { get; set; }

    /// <summary>
    /// Gets or sets the top-level filter combinator, such as and or or.
    /// </summary>
    [DataMember(Name = "logic")]
    public string Logic { get; set; }

    /// <summary>
    /// Gets or sets the filter tree.
    /// </summary>
    [DataMember(Name = "filter")]
    public Filter Filter { get; set; }

    /// <summary>
    /// Gets or sets the sorts, in order.
    /// </summary>
    [DataMember(Name = "sort")]
    public IEnumerable<Sort> Sort { get; set; }

    /// <summary>
    /// Gets or sets the grouping levels. The JSON member name is group.
    /// </summary>
    [DataMember(Name = "group")]
    public IEnumerable<GroupObject> Groups { get; set; }

    /// <summary>
    /// Gets or sets the aggregates to calculate. The JSON member name is aggregate.
    /// </summary>
    [DataMember(Name = "aggregate")]
    public IEnumerable<AggregateObject> AggregateObjects { get; set; }
}