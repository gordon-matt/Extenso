// Based on code by Ewout Stortenbeker
// CodeEngine Framework (http://www.code-engine.com/)
// Email: 4ewout@gmail.com
// The version used in here has been heavily modified from the original

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Specifies how a <c>WHERE</c> or <c>HAVING</c> condition is combined with the previous condition.
/// </summary>
public enum LogicOperator : byte
{
    /// <summary>
    /// Combines this condition with the previous one using <c>AND</c>.
    /// </summary>
    /// <remarks>
    /// The first condition in a statement is written with no leading <c>AND</c>.
    /// </remarks>
    And = 0,

    /// <summary>
    /// Combines this condition with the previous one using <c>OR</c>.
    /// </summary>
    /// <remarks>
    /// The first condition in a statement is written with no leading <c>OR</c>.
    /// </remarks>
    Or = 1
}
