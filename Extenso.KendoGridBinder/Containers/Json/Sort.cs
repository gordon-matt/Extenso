using System.Runtime.Serialization;

namespace Extenso.KendoGridBinder.Containers.Json;

/// <summary>
/// The JSON shape of one Kendo UI grid sort descriptor.
/// </summary>
[DataContract(Name = "sort")]
public class Sort
{
    /// <summary>
    /// Gets or sets the field name to sort by.
    /// </summary>
    [DataMember(Name = "field")]
    public string Field { get; set; }

    /// <summary>
    /// Gets or sets the sort direction from the JSON member dir, typically asc or desc.
    /// </summary>
    [DataMember(Name = "dir")]
    public string Dir { get; set; }

    /// <summary>
    /// Gets or sets the compare payload from the Kendo sort descriptor.
    /// </summary>
    [DataMember(Name = "compare")]
    public object Compare { get; set; }
}