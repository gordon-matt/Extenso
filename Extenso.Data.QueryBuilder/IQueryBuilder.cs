// Based on code by Ewout Stortenbeker
// CodeEngine Framework (http://www.code-engine.com/)
// Email: 4ewout@gmail.com
// The version used in here has been heavily modified from the original

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Defines a builder that produces a SQL query string.
/// </summary>
public interface IQueryBuilder
{
    /// <summary>
    /// Returns the SQL text for this query.
    /// </summary>
    /// <returns>The SQL statement represented by this builder.</returns>
    string BuildQuery();
}
