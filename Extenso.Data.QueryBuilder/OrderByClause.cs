// Based on code by Ewout Stortenbeker
// CodeEngine Framework (http://www.code-engine.com/)
// Email: 4ewout@gmail.com
// The version used in here has been heavily modified from the original

using System.Diagnostics;

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Stores one expression of an <c>ORDER BY</c> clause.
/// </summary>
[DebuggerDisplay("{FieldName} {SortDirection}")]
public struct OrderByClause
{
    /// <summary>
    /// Stores the sort expression. The query builder quotes it before creating the clause and does not quote it again.
    /// </summary>
    public string FieldName;

    /// <summary>
    /// Stores the direction emitted for <see cref="FieldName"/>.
    /// </summary>
    public SortDirection SortDirection;

    /// <summary>
    /// Initializes a clause that sorts <paramref name="field"/> in ascending order.
    /// </summary>
    /// <param name="field">The sort expression to emit. It is stored as given and is not quoted again.</param>
    public OrderByClause(string field)
    {
        FieldName = field;
        SortDirection = SortDirection.Ascending;
    }

    /// <summary>
    /// Initializes a clause that sorts <paramref name="field"/> in the specified direction.
    /// </summary>
    /// <param name="field">The sort expression to emit. It is stored as given and is not quoted again.</param>
    /// <param name="order"><see cref="SortDirection.Ascending"/> emits <c>ASC</c>. <see cref="SortDirection.Descending"/> emits <c>DESC</c>.</param>
    public OrderByClause(string field, SortDirection order)
    {
        FieldName = field;
        SortDirection = order;
    }
}
