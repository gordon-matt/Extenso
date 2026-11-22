using System.Data;

namespace Extenso.Data;

/// <summary>
/// Provides extension methods that map a <see cref="DbType"/> onto a <see cref="SqlDbType"/> or a CLR type.
/// </summary>
public static class DbTypeExtensions
{
    extension(DbType dbType)
    {
        /// <summary>
        /// Maps this <see cref="DbType"/> to the corresponding <see cref="SqlDbType"/>.
        /// </summary>
        /// <returns>The SQL Server type used for this value, such as <see cref="SqlDbType.NVarChar"/> for <see cref="DbType.String"/>.</returns>
        /// <exception cref="InvalidOperationException">This <see cref="DbType"/> has no mapping.</exception>
        public SqlDbType ToSqlDbType() => DataTypeConvertor.GetSqlDbType(dbType);

        /// <summary>
        /// Maps this <see cref="DbType"/> to the CLR type used to read and write its values.
        /// </summary>
        /// <returns>
        /// The mapped CLR type. <see cref="DbType.Xml"/> maps to <see cref="System.Data.SqlTypes.SqlXml"/>,
        /// <see cref="DbType.Date"/> maps to <see cref="DateOnly"/>, and <see cref="DbType.Currency"/> maps to <see cref="decimal"/>.
        /// </returns>
        /// <remarks>
        /// The result is <see cref="object"/> only when the lookup returns <see langword="null"/>.
        /// An unmapped <see cref="DbType"/> throws <see cref="InvalidOperationException"/> instead.
        /// </remarks>
        public Type ToSystemType()
        {
            var type = DataTypeConvertor.GetSystemType(dbType);
            return type ?? typeof(object);
        }
    }
}