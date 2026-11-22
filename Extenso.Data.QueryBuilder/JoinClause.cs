// Based on code by Ewout Stortenbeker
// CodeEngine Framework (http://www.code-engine.com/)
// Email: 4ewout@gmail.com
// The version used in here has been heavily modified from the original

using System.Diagnostics;

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Stores one <c>JOIN</c> for a <c>SELECT</c> statement.
/// </summary>
/// <remarks>
/// The emitted condition compares <see cref="FromTable"/>.<see cref="FromColumn"/> with <see cref="ToTable"/>.<see cref="ToColumn"/>.
/// <see cref="ToTable"/> is the table named after the join keyword.
/// </remarks>
[DebuggerDisplay("{JoinType} {FromTable}.{FromColumn} {ComparisonOperator} {ToTable}.{ToColumn}")]
public struct JoinClause
{
    /// <summary>
    /// Stores the join keyword to emit.
    /// </summary>
    public JoinType JoinType;

    /// <summary>
    /// Stores the table on the left side of the <c>ON</c> comparison.
    /// </summary>
    public string FromTable;

    /// <summary>
    /// Stores the column on the left side of the <c>ON</c> comparison.
    /// </summary>
    public string FromColumn;

    /// <summary>
    /// Stores the comparison between <see cref="FromColumn"/> and <see cref="ToColumn"/>.
    /// </summary>
    public ComparisonOperator ComparisonOperator;

    /// <summary>
    /// Stores the table named after the join keyword and used on the right side of the <c>ON</c> comparison.
    /// </summary>
    public string ToTable;

    /// <summary>
    /// Stores the column on the right side of the <c>ON</c> comparison.
    /// </summary>
    public string ToColumn;

    /// <summary>
    /// Initializes a join from <paramref name="fromTableName"/> to <paramref name="toTableName"/>.
    /// </summary>
    /// <param name="join">The join keyword to emit.</param>
    /// <param name="toTableName">The table named after the join keyword.</param>
    /// <param name="toColumnName">The column from <paramref name="toTableName"/> on the right side of the comparison.</param>
    /// <param name="comparisonOperator">The comparison between the two columns.</param>
    /// <param name="fromTableName">The table on the left side of the comparison.</param>
    /// <param name="fromColumnName">The column from <paramref name="fromTableName"/> on the left side of the comparison.</param>
    public JoinClause(
        JoinType join,
        string toTableName,
        string toColumnName,
        ComparisonOperator comparisonOperator,
        string fromTableName,
        string fromColumnName)
    {
        JoinType = join;
        FromTable = fromTableName;
        FromColumn = fromColumnName;
        ComparisonOperator = comparisonOperator;
        ToTable = toTableName;
        ToColumn = toColumnName;
    }
}
