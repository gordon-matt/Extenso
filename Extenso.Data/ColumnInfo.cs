using System.Data;
using System.Diagnostics;

namespace Extenso.Data;

// TODO: Should take into account that sometimes a column can be both a primary and foreign key (composite keys)
/// <summary>
/// Describes whether a column participates in a primary key or a foreign key.
/// </summary>
/// <remarks>
/// A column that is both a primary key and a foreign key is reported as <see cref="PrimaryKey"/> only.
/// </remarks>
public enum KeyType : byte
{
    /// <summary>
    /// The column is not part of a primary key or a foreign key.
    /// </summary>
    None = 0,

    /// <summary>
    /// The column is part of the table's primary key.
    /// </summary>
    PrimaryKey = 1,

    /// <summary>
    /// The column is part of a foreign key.
    /// </summary>
    ForeignKey = 2
}

/// <summary>
/// Describes one column returned from a database schema query.
/// </summary>
[DebuggerDisplay("{ColumnName} ({DataTypeNative})")]
public class ColumnInfo
{
    /// <summary>
    /// Gets or sets the column name.
    /// </summary>
    public string ColumnName { get; set; }

    /// <summary>
    /// Gets or sets the 1-based position of the column in the table, as reported by the schema.
    /// </summary>
    public int OrdinalPosition { get; set; }

    /// <summary>
    /// Gets or sets the column's default-value expression, or an empty string when the schema reports none.
    /// </summary>
    public string DefaultValue { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the column accepts <see langword="null"/>.
    /// </summary>
    public bool IsNullable { get; set; }

    /// <summary>
    /// Gets or sets the column type mapped to <see cref="DbType"/>.
    /// </summary>
    /// <remarks>
    /// Provider type names that cannot be mapped are stored as <see cref="DbType.Object"/>.
    /// </remarks>
    public DbType DataType { get; set; }

    /// <summary>
    /// Gets or sets the provider's native type name, such as <c>nvarchar</c> or <c>int</c>.
    /// </summary>
    public string DataTypeNative { get; set; }

    /// <summary>
    /// Gets or sets the maximum length for a character or binary column, in characters or bytes as reported by the schema.
    /// </summary>
    public long MaximumLength { get; set; }

    /// <summary>
    /// Gets or sets the numeric precision.
    /// </summary>
    public int Precision { get; set; }

    /// <summary>
    /// Gets or sets the numeric scale.
    /// </summary>
    public int Scale { get; set; }

    /// <summary>
    /// Gets or sets whether the column is part of a primary key or a foreign key.
    /// </summary>
    public KeyType KeyType { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the column generates its own values, such as a SQL Server <c>IDENTITY</c> or a PostgreSQL sequence.
    /// </summary>
    public bool IsAutoIncremented { get; set; }
}