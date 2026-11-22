using System.Diagnostics;

namespace Extenso.Data;

/// <summary>
/// Describes one foreign-key relationship between a referencing column and the primary-key column it references.
/// </summary>
[DebuggerDisplay("{ForeignKeyName}")]
public sealed class ForeignKeyInfo
{
    /// <summary>
    /// Gets or sets the name of the table that contains the foreign key.
    /// </summary>
    public string ForeignKeyTable { get; set; }

    /// <summary>
    /// Gets or sets the name of the foreign-key column.
    /// </summary>
    public string ForeignKeyColumn { get; set; }

    /// <summary>
    /// Gets or sets the name of the table that contains the referenced primary key.
    /// </summary>
    public string PrimaryKeyTable { get; set; }

    /// <summary>
    /// Gets or sets the name of the referenced primary-key column.
    /// </summary>
    public string PrimaryKeyColumn { get; set; }

    /// <summary>
    /// Gets or sets the name of the primary-key constraint. Schema queries that do not return it leave this empty.
    /// </summary>
    public string PrimaryKeyName { get; set; }

    /// <summary>
    /// Gets or sets the name of the foreign-key constraint.
    /// </summary>
    public string ForeignKeyName { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForeignKeyInfo"/> class with empty properties.
    /// </summary>
    public ForeignKeyInfo()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForeignKeyInfo"/> class from the table, column, and constraint names.
    /// </summary>
    /// <param name="fkTable">The table that contains the foreign key.</param>
    /// <param name="fkColumn">The foreign-key column.</param>
    /// <param name="pkTable">The table that contains the referenced primary key.</param>
    /// <param name="pkColumn">The referenced primary-key column.</param>
    /// <param name="primaryKeyName">The primary-key constraint name.</param>
    /// <param name="foreignKeyName">The foreign-key constraint name.</param>
    public ForeignKeyInfo(string fkTable, string fkColumn, string pkTable, string pkColumn, string primaryKeyName, string foreignKeyName)
    {
        ForeignKeyTable = fkTable;
        ForeignKeyColumn = fkColumn;
        PrimaryKeyTable = pkTable;
        PrimaryKeyColumn = pkColumn;
        PrimaryKeyName = primaryKeyName;
        ForeignKeyName = foreignKeyName;
    }
}