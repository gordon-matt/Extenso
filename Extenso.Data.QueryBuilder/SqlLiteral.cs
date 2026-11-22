using System.Diagnostics;

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Represents SQL text that is inserted into a statement without quoting or escaping.
/// </summary>
/// <remarks>
/// The text is concatenated exactly as written. Validate it before use when it contains user input, because the builder does not parameterize it.
/// </remarks>
[DebuggerDisplay("{Value}")]
public class SqlLiteral
{
    /// <summary>
    /// Gets or sets the SQL text to insert.
    /// </summary>
    public string Value { get; set; }

    /// <summary>
    /// Initializes the literal with the SQL text to insert.
    /// </summary>
    /// <param name="value">The SQL text to concatenate unchanged. <see langword="null"/> is stored and later rejected by select-list methods that use it as a dictionary key.</param>
    public SqlLiteral(string value)
    {
        Value = value;
    }
}
