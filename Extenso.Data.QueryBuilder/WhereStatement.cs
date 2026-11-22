namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Stores the conditions for a <c>WHERE</c> or <c>HAVING</c> clause.
/// </summary>
/// <remarks>
/// When <see cref="Literal"/> is not empty, the query builder emits that text and ignores the conditions in this list.
/// </remarks>
public class WhereStatement : List<WhereClause>
{
    /// <summary>
    /// Gets or sets raw SQL used as the entire <c>WHERE</c> or <c>HAVING</c> body.
    /// </summary>
    /// <remarks>
    /// The text is inserted after the keyword with no quoting. When it is not empty, the conditions in this list are not emitted.
    /// </remarks>
    public string Literal { get; set; }

    /// <summary>
    /// Creates a statement whose body is raw SQL and whose condition list is empty.
    /// </summary>
    /// <param name="literal">The text to place after <c>WHERE</c> or <c>HAVING</c>. It is not quoted or validated.</param>
    /// <returns>A statement with <see cref="Literal"/> set to <paramref name="literal"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="literal"/> is <see langword="null"/> or empty.</exception>
    public static WhereStatement CreateFromLiteral(string literal) => string.IsNullOrEmpty(literal)
        ? throw new ArgumentNullException(nameof(literal))
        : new WhereStatement
        {
            Literal = literal
        };

    /// <summary>
    /// Adds a condition to this statement.
    /// </summary>
    /// <param name="clause">The condition to append.</param>
    /// <returns>This statement, so calls can be chained.</returns>
    public WhereStatement AddClause(WhereClause clause)
    {
        Add(clause);
        return this;
    }
}
