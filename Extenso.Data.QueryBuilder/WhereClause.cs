using System.Diagnostics;

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Stores one comparison, or a parenthesized group of comparisons, for a <c>WHERE</c> or <c>HAVING</c> clause.
/// </summary>
/// <remarks>
/// <para>
/// The first condition in a statement is written with no leading <c>AND</c> or <c>OR</c>.
/// Each later condition is preceded by <c>OR</c> when <see cref="LogicOperator"/> is <see cref="LogicOperator.Or"/>, and by <c>AND</c> otherwise.
/// </para>
/// <para>
/// <see cref="AddSubClause"/> nests further conditions. A clause that has subclauses, and a clause created with <see cref="CreateContainer"/>, is wrapped in parentheses.
/// When a clause has its own comparison and also has subclauses, that comparison is combined with the subclauses by <c>AND</c>.
/// The first subclause's <see cref="LogicOperator"/> is not used for that join. Operators between the subclauses themselves are used.
/// A container has no comparison of its own, so only the subclauses' operators are emitted inside the parentheses.
/// </para>
/// </remarks>
/// <example>
/// The following group has the shape <c>(Name = 'A' OR Name = 'B')</c> before identifier quoting:
/// <code>
/// var grouped = WhereClause.CreateContainer(LogicOperator.And);
/// grouped.AddSubClause(new WhereClause(LogicOperator.And, "Products", "Name", ComparisonOperator.EqualTo, "A"));
/// grouped.AddSubClause(new WhereClause(LogicOperator.Or, "Products", "Name", ComparisonOperator.EqualTo, "B"));
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class WhereClause
{
    /// <summary>
    /// Gets a value indicating whether this instance only groups subclauses and has no comparison of its own.
    /// </summary>
    public bool IsContainerOnly { get; private set; }

    private WhereClause()
    {
        SubClauses = [];
    }

    /// <summary>
    /// Initializes a comparison condition.
    /// </summary>
    /// <param name="logicOperator">The operator that combines this condition with the previous one. The first condition in a statement is written with no leading <c>AND</c> or <c>OR</c>.</param>
    /// <param name="table">The table that contains <paramref name="column"/>.</param>
    /// <param name="column">The column to compare.</param>
    /// <param name="comparisonOperator">The comparison to apply to <paramref name="value"/>.</param>
    /// <param name="value">The value to compare against. Formatting is performed when the query is built.</param>
    public WhereClause(LogicOperator logicOperator, string table, string column, ComparisonOperator comparisonOperator, object value)
    {
        LogicOperator = logicOperator;
        Table = table;
        Column = column;
        ComparisonOperator = comparisonOperator;
        Value = value;
        SubClauses = [];
        IsContainerOnly = false;
    }

    /// <summary>
    /// Creates a grouping clause that has no comparison of its own.
    /// </summary>
    /// <param name="logicOperator">The operator that combines the group with the previous condition. The first condition in a statement is written with no leading <c>AND</c> or <c>OR</c>.</param>
    /// <returns>A clause whose <see cref="IsContainerOnly"/> value is <see langword="true"/>.</returns>
    public static WhereClause CreateContainer(LogicOperator logicOperator) => new()
    {
        IsContainerOnly = true,
        LogicOperator = logicOperator
    };

    /// <summary>
    /// Gets the operator that combines this condition with the previous one.
    /// </summary>
    public LogicOperator LogicOperator { get; private set; }

    /// <summary>
    /// Gets the table that contains <see cref="Column"/>.
    /// </summary>
    public string Table { get; private set; }

    /// <summary>
    /// Gets the column compared by this condition.
    /// </summary>
    public string Column { get; private set; }

    /// <summary>
    /// Gets the comparison applied to <see cref="Value"/>.
    /// </summary>
    public ComparisonOperator ComparisonOperator { get; private set; }

    /// <summary>
    /// Gets the value compared with <see cref="Column"/>.
    /// </summary>
    public object Value { get; private set; }

    /// <summary>
    /// Gets the nested conditions rendered inside this clause.
    /// </summary>
    public ICollection<WhereClause> SubClauses { get; private set; }

    /// <summary>
    /// Adds a nested condition to this clause.
    /// </summary>
    /// <param name="clause">The nested condition to append.</param>
    /// <returns>This clause, so calls can be chained.</returns>
    /// <remarks>
    /// When this clause has its own comparison, the builder combines that comparison with the nested conditions using <c>AND</c>.
    /// Use <see cref="CreateContainer"/> when the nested conditions must supply the only operators inside the parentheses.
    /// </remarks>
    public WhereClause AddSubClause(WhereClause clause)
    {
        SubClauses.Add(clause);
        return this;
    }

    private string DebuggerDisplay => IsContainerOnly
        ? "Container"
        : $"{LogicOperator} {Table}.{Column} {ComparisonOperator} {Value} - Sub Clauses: {SubClauses.Count}";
}
