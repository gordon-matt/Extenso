namespace Extenso.KendoGridBinder.Containers;

/// <summary>
/// One sort level from a Kendo UI grid request, applied as a dynamic LINQ order-by clause.
/// </summary>
public class SortObject
{
    /// <summary>
    /// Initializes a sort for <paramref name="field"/> in <paramref name="direction"/>.
    /// </summary>
    /// <param name="field">The field name to sort by. A view-model name is later rewritten to an entity path when a map exists.</param>
    /// <param name="direction">The direction appended to the order-by clause, typically asc or desc.</param>
    public SortObject(string field, string direction)
    {
        Field = field;
        Direction = direction;
    }

    /// <summary>
    /// Gets or sets the field name to sort by.
    /// </summary>
    public string Field { get; set; }
    /// <summary>
    /// Gets or sets the sort direction passed through to dynamic LINQ, typically asc or desc.
    /// </summary>
    public string Direction { get; set; }
}