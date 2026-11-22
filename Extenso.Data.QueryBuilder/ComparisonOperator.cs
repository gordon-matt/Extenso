// Based on code by Ewout Stortenbeker
// CodeEngine Framework (http://www.code-engine.com/)
// Email: 4ewout@gmail.com
// The version used in here has been heavily modified from the original

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Specifies the comparison written into a <c>WHERE</c>, <c>HAVING</c>, or <c>JOIN</c> condition.
/// </summary>
/// <remarks>
/// <see langword="null"/> and <see cref="DBNull.Value"/> are valid only for <see cref="EqualTo"/> and <see cref="NotEqualTo"/>.
/// Any other operator causes query building to throw <see cref="Exception"/>.
/// </remarks>
public enum ComparisonOperator : byte
{
    /// <summary>
    /// Compares the column and the value with <c>=</c>.
    /// </summary>
    /// <remarks>
    /// A <see langword="null"/> or <see cref="DBNull.Value"/> value is emitted as <c>IS NULL</c>.
    /// </remarks>
    EqualTo = 0,

    /// <summary>
    /// Compares the column and the value with <c>&lt;&gt;</c>.
    /// </summary>
    /// <remarks>
    /// A <see langword="null"/> or <see cref="DBNull.Value"/> value is emitted as <c>IS NOT NULL</c>.
    /// </remarks>
    NotEqualTo = 1,

    /// <summary>
    /// Compares the column to the formatted value with <c>LIKE</c>. The caller supplies any wildcard characters.
    /// </summary>
    Like = 2,

    /// <summary>
    /// Emits <c>NOT column LIKE value</c>. The caller supplies any wildcard characters.
    /// </summary>
    NotLike = 3,

    /// <summary>
    /// Compares the column and the value with <c>&gt;</c>.
    /// </summary>
    GreaterThan = 4,

    /// <summary>
    /// Compares the column and the value with <c>&gt;=</c>.
    /// </summary>
    GreaterThanOrEqualTo = 5,

    /// <summary>
    /// Compares the column and the value with <c>&lt;</c>.
    /// </summary>
    LessThan = 6,

    /// <summary>
    /// Compares the column and the value with <c>&lt;=</c>.
    /// </summary>
    LessThanOrEqualTo = 7,

    /// <summary>
    /// Tests whether the column matches a list of values.
    /// </summary>
    /// <remarks>
    /// A collection is formatted as a comma-separated <c>IN</c> list.
    /// A collection of <see cref="DateTime"/> values is expanded instead of being written as <c>IN</c>.
    /// The time of day on each value is discarded. Each value becomes a range from that date at midnight inclusive to the next midnight exclusive, and the ranges are combined with <c>OR</c>.
    /// An empty generic collection of <see cref="DateTime"/> emits an empty parenthesized group. An empty non-generic collection is written as <c>IN (NULL)</c>.
    /// </remarks>
    In = 8,

    /// <summary>
    /// Emits <c>column LIKE '%value%'</c>.
    /// </summary>
    /// <remarks>
    /// The value is converted with its default string form, wrapped in <c>%</c>, and then quoted. Embedded single quotes in that text are doubled.
    /// A <see cref="SqlLiteral"/> is not inserted as raw SQL.
    /// </remarks>
    Contains = 9,

    /// <summary>
    /// Emits <c>NOT column LIKE '%value%'</c>.
    /// </summary>
    /// <remarks>
    /// The value is converted with its default string form, wrapped in <c>%</c>, and then quoted. Embedded single quotes in that text are doubled.
    /// <c>NOT</c> is written before the column. A <see cref="SqlLiteral"/> is not inserted as raw SQL.
    /// </remarks>
    NotContains = 10,

    /// <summary>
    /// Emits <c>column LIKE 'value%'</c>.
    /// </summary>
    /// <remarks>
    /// The value is converted with its default string form, followed by <c>%</c>, and then quoted. Embedded single quotes in that text are doubled.
    /// A <see cref="SqlLiteral"/> is not inserted as raw SQL.
    /// </remarks>
    StartsWith = 11,

    /// <summary>
    /// Emits <c>column LIKE '%value'</c>.
    /// </summary>
    /// <remarks>
    /// The value is converted with its default string form, preceded by <c>%</c>, and then quoted. Embedded single quotes in that text are doubled.
    /// A <see cref="SqlLiteral"/> is not inserted as raw SQL.
    /// </remarks>
    EndsWith = 12,

    /// <summary>
    /// Emits <c>column &amp; value &lt;&gt; 0</c>.
    /// </summary>
    /// <remarks>
    /// <c>value</c> is inserted with its default string form. It is not passed through comparison-value formatting, so a <see cref="SqlLiteral"/> contributes its type name rather than <see cref="SqlLiteral.Value"/>.
    /// </remarks>
    HasFlag = 13
}
