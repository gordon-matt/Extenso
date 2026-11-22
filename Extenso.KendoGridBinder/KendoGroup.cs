namespace Extenso.KendoGridBinder;

/// <summary>
/// One group in a Kendo UI grid response. Property names are lowercase so the serialized JSON matches the Kendo group schema.
/// </summary>
public class KendoGroup
{
    // ReSharper disable InconsistentNaming
    /// <summary>
    /// Gets or sets the name of the field this group is keyed by.
    /// </summary>
    public string field { get; set; }

    /// <summary>
    /// Gets or sets the aggregate values calculated for this group.
    /// </summary>
    public object aggregates { get; set; }
    /// <summary>
    /// Gets or sets the child groups when <see cref="hasSubgroups"/> is <see langword="true"/>; otherwise the rows that belong to this group.
    /// </summary>
    public object items { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether <see cref="items"/> contains nested groups.
    /// </summary>
    public bool hasSubgroups { get; set; }
    /// <summary>
    /// Gets or sets the key value for this group.
    /// </summary>
    public object value { get; set; }
    // ReSharper restore InconsistentNaming
}