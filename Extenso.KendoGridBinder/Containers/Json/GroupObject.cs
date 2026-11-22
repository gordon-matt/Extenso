using System.Runtime.Serialization;

namespace Extenso.KendoGridBinder.Containers.Json;

/// <summary>
/// The JSON shape of one Kendo UI grid group level, including the aggregates calculated for that group.
/// </summary>
[DataContract(Name = "group")]
public class GroupObject
{
    /// <summary>
    /// Gets or sets the field name to group by.
    /// </summary>
    [DataMember(Name = "field")]
    public string Field { get; set; }

    /// <summary>
    /// Gets or sets the group sort direction from the JSON member dir. The constructor sets this to asc.
    /// </summary>
    [DataMember(Name = "dir")]
    public string Direction { get; set; }

    /// <summary>
    /// Gets or sets the aggregates to calculate for this group.
    /// </summary>
    [DataMember(Name = "aggregates")]
    public IEnumerable<AggregateObject> AggregateObjects { get; set; }

    /// <summary>
    /// Initializes a group whose <see cref="Direction"/> is asc.
    /// </summary>
    public GroupObject()
    {
        Direction = "asc";
    }
}