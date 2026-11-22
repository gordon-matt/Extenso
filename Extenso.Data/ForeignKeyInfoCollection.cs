using System.Diagnostics;

namespace Extenso.Data;

/// <summary>
/// A list of <see cref="ForeignKeyInfo"/> values that can also be looked up by foreign-key column name.
/// </summary>
[DebuggerDisplay("Count: {Count}")]
public sealed class ForeignKeyInfoCollection : List<ForeignKeyInfo>
{
    /// <summary>
    /// Gets the foreign key whose referencing column has the given name.
    /// </summary>
    /// <param name="fkColumnName">The <see cref="ForeignKeyInfo.ForeignKeyColumn"/> to find. The comparison is ordinal and case-sensitive.</param>
    /// <returns>The matching foreign key, or <see langword="null"/> when no entry has that column name.</returns>
    /// <exception cref="InvalidOperationException">More than one foreign key uses <paramref name="fkColumnName"/>.</exception>
    public ForeignKeyInfo this[string fkColumnName] => this.SingleOrDefault(x => x.ForeignKeyColumn == fkColumnName);

    /// <summary>
    /// Determines whether a foreign key references the given column name.
    /// </summary>
    /// <param name="fkColumnName">The <see cref="ForeignKeyInfo.ForeignKeyColumn"/> to find. The comparison is ordinal and case-sensitive.</param>
    /// <returns><see langword="true"/> if a foreign key uses <paramref name="fkColumnName"/>; otherwise, <see langword="false"/>.</returns>
    public bool Contains(string fkColumnName) => this.Any(x => x.ForeignKeyColumn == fkColumnName);
}