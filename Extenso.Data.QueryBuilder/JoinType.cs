// Based on code by Ewout Stortenbeker
// CodeEngine Framework (http://www.code-engine.com/)
// Email: 4ewout@gmail.com
// The version used in here has been heavily modified from the original

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Specifies the <c>JOIN</c> keyword written into a <c>SELECT</c> statement.
/// </summary>
public enum JoinType : byte
{
    /// <summary>
    /// Emits <c>INNER JOIN</c>, which keeps rows that match in both tables.
    /// </summary>
    InnerJoin,

    /// <summary>
    /// Emits the text <c>OUTER JOIN</c>.
    /// </summary>
    /// <remarks>
    /// The keyword text is <c>OUTER JOIN</c>, with no <c>LEFT</c>, <c>RIGHT</c>, or <c>FULL</c> qualifier.
    /// </remarks>
    OuterJoin,

    /// <summary>
    /// Emits <c>LEFT JOIN</c>, which keeps every row from the left table.
    /// </summary>
    LeftJoin,

    /// <summary>
    /// Emits <c>RIGHT JOIN</c>, which keeps every row from the right table.
    /// </summary>
    RightJoin
}
