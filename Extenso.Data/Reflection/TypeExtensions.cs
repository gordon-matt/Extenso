using System.Data;

namespace Extenso.Data.Reflection;

/// <summary>
/// Provides extension methods that map a CLR <see cref="Type"/> onto <see cref="DbType"/> and <see cref="SqlDbType"/>.
/// </summary>
public static class TypeExtensions
{
    extension(Type type)
    {
        /// <summary>
        /// Maps this CLR type to a <see cref="DbType"/>.
        /// </summary>
        /// <returns>The database type used for values of this type.</returns>
        /// <exception cref="InvalidOperationException">This type has no mapping. See <see cref="DataTypeConvertor.GetDbType(Type)"/>.</exception>
        public DbType ToDbType() => DataTypeConvertor.GetDbType(type);

        /// <summary>
        /// Maps this CLR type to a <see cref="SqlDbType"/>.
        /// </summary>
        /// <returns>The SQL Server type used for values of this type.</returns>
        /// <exception cref="InvalidOperationException">This type has no mapping. See <see cref="DataTypeConvertor.GetSqlDbType(Type)"/>.</exception>
        public SqlDbType ToSqlDbType() => DataTypeConvertor.GetSqlDbType(type);
    }
}