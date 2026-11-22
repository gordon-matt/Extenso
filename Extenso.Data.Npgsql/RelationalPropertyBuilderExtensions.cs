using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Extenso.Data.Npgsql;

/// <summary>
/// Provides an extension method that stores an Npgsql column type on a <see cref="PropertyBuilder"/>.
/// </summary>
public static class RelationalPropertyBuilderExtensions
{
    extension(PropertyBuilder propertyBuilder)
    {
        /// <summary>
        /// Stores <paramref name="typeName"/> as the Npgsql column type for this property.
        /// </summary>
        /// <param name="typeName">The PostgreSQL type name to store.</param>
        /// <returns>This property builder, so further configuration can be chained.</returns>
        /// <remarks>
        /// The name is written to the <c>Npgsql:ColumnType</c> annotation.
        /// </remarks>
        public PropertyBuilder ForNpgsqlHasColumnType(string typeName) => propertyBuilder.HasAnnotation("Npgsql:ColumnType", typeName);
    }
}