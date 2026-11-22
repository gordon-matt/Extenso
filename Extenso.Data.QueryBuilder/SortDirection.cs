namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Specifies the direction of one <c>ORDER BY</c> expression.
/// </summary>
public enum SortDirection : byte
{
    /// <summary>
    /// Sorts from lowest to highest and emits <c>ASC</c>.
    /// </summary>
    Ascending = 0,

    /// <summary>
    /// Sorts from highest to lowest and emits <c>DESC</c>.
    /// </summary>
    Descending = 1
}
