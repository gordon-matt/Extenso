namespace Extenso.KendoGridBinder.Containers;

/// <summary>
/// The top-level Kendo filter: a combinator plus the comparisons that <see cref="KendoGrid{TEntity, TViewModel}"/> joins into one where clause.
/// </summary>
public class FilterObjectWrapper
{
    /// <summary>
    /// Gets or sets the combinator that joins <see cref="FilterObjects"/>, such as and or or.
    /// </summary>
    public string Logic { get; set; }

    /// <summary>
    /// Gets or sets the comparisons, or comparison pairs, that make up this filter.
    /// </summary>
    public IEnumerable<FilterObject> FilterObjects { get; set; }

    /// <summary>
    /// Gets the dynamic LINQ operator for <see cref="Logic"/>: &amp;&amp; when the logic is and, || when it is or, and <see langword="null"/> for any other value.
    /// </summary>
    public string LogicToken => Logic switch
    {
        "and" => "&&",
        "or" => "||",
        _ => null,
    };
}