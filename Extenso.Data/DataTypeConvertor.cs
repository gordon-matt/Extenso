using System.Data;
using Extenso.Data.Common;

namespace Extenso.Data;

/// <summary>
/// Maps between <see cref="Type"/>, <see cref="DbType"/>, and <see cref="SqlDbType"/>.
/// </summary>
/// <remarks>
/// Each method looks the value up in a fixed table and throws <see cref="InvalidOperationException"/> when it is not mapped.
/// Notable mappings include <see cref="DbType.Date"/> to <see cref="DateOnly"/>, <see cref="DbType.Currency"/> to <see cref="decimal"/>,
/// and <see cref="DbType.Xml"/> to <see cref="System.Data.SqlTypes.SqlXml"/>. <see cref="byte"/> arrays are mapped from SQL types, not from <see cref="Type"/>.
/// </remarks>
public static class DataTypeConvertor
{
    /// <summary>
    /// Gets the CLR type used for values of <paramref name="dbType"/>.
    /// </summary>
    /// <param name="dbType">The provider-independent database type.</param>
    /// <returns>The mapped CLR type.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="dbType"/> has no mapping.</exception>
    public static Type GetSystemType(DbType dbType) => DbTypeConverter.ToSystemType(dbType);

    /// <summary>
    /// Gets the CLR type used for values of <paramref name="sqlDbType"/>.
    /// </summary>
    /// <param name="sqlDbType">The SQL Server type.</param>
    /// <returns>The mapped CLR type. Character types map to <see cref="string"/>, and binary types map to a <see cref="byte"/> array.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="sqlDbType"/> has no mapping.</exception>
    public static Type GetSystemType(SqlDbType sqlDbType) => SqlDbTypeConverter.ToSystemType(sqlDbType);

    /// <summary>
    /// Gets the <see cref="DbType"/> used for values of <paramref name="type"/>.
    /// </summary>
    /// <param name="type">The CLR type. <see cref="string"/> maps to <see cref="DbType.String"/>, and <see cref="Uri"/> maps to <see cref="DbType.String"/>.</param>
    /// <returns>The mapped database type.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="type"/> has no mapping.</exception>
    public static DbType GetDbType(Type type) => SystemTypeConverter.ToDbType(type);

    /// <summary>
    /// Gets the <see cref="DbType"/> that corresponds to <paramref name="sqlDbType"/>.
    /// </summary>
    /// <param name="sqlDbType">The SQL Server type.</param>
    /// <returns>The mapped database type. Money types map to <see cref="DbType.Currency"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="sqlDbType"/> has no mapping.</exception>
    public static DbType GetDbType(SqlDbType sqlDbType) => SqlDbTypeConverter.ToDbType(sqlDbType);

    /// <summary>
    /// Gets the <see cref="SqlDbType"/> used for values of <paramref name="type"/>.
    /// </summary>
    /// <param name="type">The CLR type. <see cref="string"/> maps to <see cref="SqlDbType.NVarChar"/>.</param>
    /// <returns>The mapped SQL Server type.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="type"/> has no mapping.</exception>
    public static SqlDbType GetSqlDbType(Type type) => SystemTypeConverter.ToSqlDbType(type);

    /// <summary>
    /// Gets the <see cref="SqlDbType"/> that corresponds to <paramref name="dbType"/>.
    /// </summary>
    /// <param name="dbType">The provider-independent database type.</param>
    /// <returns>The mapped SQL Server type. <see cref="DbType.String"/> maps to <see cref="SqlDbType.NVarChar"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="dbType"/> has no mapping.</exception>
    public static SqlDbType GetSqlDbType(DbType dbType) => DbTypeConverter.ToSqlDbType(dbType);
}