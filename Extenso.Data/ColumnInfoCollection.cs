using System.Diagnostics;

namespace Extenso.Data;

/// <summary>
/// A list of <see cref="ColumnInfo"/> values that can also be looked up by column name.
/// </summary>
[DebuggerDisplay("Count: {Count}")]
public sealed class ColumnInfoCollection : List<ColumnInfo>
{
    /// <summary>
    /// Gets the column with the given name.
    /// </summary>
    /// <param name="name">The <see cref="ColumnInfo.ColumnName"/> to find. The comparison is ordinal and case-sensitive.</param>
    /// <returns>The matching column, or <see langword="null"/> when no column has that name.</returns>
    /// <exception cref="InvalidOperationException">More than one column has <paramref name="name"/>.</exception>
    public ColumnInfo this[string name] => this.SingleOrDefault(x => x.ColumnName == name);

    /// <summary>
    /// Determines whether the collection contains a column with the given name.
    /// </summary>
    /// <param name="name">The <see cref="ColumnInfo.ColumnName"/> to find. The comparison is ordinal and case-sensitive.</param>
    /// <returns><see langword="true"/> if a column named <paramref name="name"/> is present; otherwise, <see langword="false"/>.</returns>
    public bool Contains(string name) => this.Any(x => x.ColumnName == name);
}