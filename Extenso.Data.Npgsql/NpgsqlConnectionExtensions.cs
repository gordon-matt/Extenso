using System.Data;
using Extenso.Data.Common;
using Npgsql;

namespace Extenso.Data.Npgsql;

/// <summary>
/// Provides extension methods that read schema information and row counts from an <see cref="NpgsqlConnection"/>.
/// </summary>
public static class NpgsqlConnectionExtensions
{
    extension(NpgsqlConnection connection)
    {
        /// <summary>
        /// Returns column details for <paramref name="tableName"/> in <paramref name="schema"/>, including nullability, length, numeric precision, key role, and a mapped <see cref="DbType"/>.
        /// </summary>
        /// <param name="tableName">The table whose columns are read from <c>information_schema.columns</c>.</param>
        /// <param name="schema">The schema that contains <paramref name="tableName"/>. The default is <c>public</c>.</param>
        /// <returns>
        /// A <see cref="ColumnInfoCollection"/> with one entry per column. The collection is empty when the table has no columns in that schema.
        /// </returns>
        /// <remarks>
        /// <para>
        /// The column query and the primary-key query each open this connection when it is closed.
        /// The column query closes it again when this method opened it, including when that query fails.
        /// The primary-key query closes it only when that query returns normally.
        /// </para>
        /// <para>
        /// A column default that contains the text <c>nextval</c> is treated as an identity: <see cref="ColumnInfo.IsAutoIncremented"/> is set and the stored default is cleared.
        /// A null column default is stored as an empty string.
        /// <see cref="ColumnInfo.IsNullable"/> is <see langword="false"/> when <c>is_nullable</c> is <c>NO</c> or null, and <see langword="true"/> otherwise.
        /// Ordinal position, precision, and scale stay 0 when the schema value is null.
        /// </para>
        /// <para>
        /// A <c>bit</c> column is reported as <see cref="DbType.Boolean"/> when its maximum length is 1, and as <see cref="DbType.Binary"/> otherwise.
        /// An unrecognized type name is reported as <see cref="DbType.Object"/>.
        /// Any exception thrown while reading or mapping the native type is caught, and that column is also reported as <see cref="DbType.Object"/>.
        /// </para>
        /// <para>
        /// A column whose name is returned by <see cref="GetForeignKeyData(NpgsqlConnection, string, string)"/> is marked <see cref="KeyType.ForeignKey"/> unless it is part of the primary key, in which case it is marked <see cref="KeyType.PrimaryKey"/>.
        /// </para>
        /// </remarks>
        public ColumnInfoCollection GetColumnData(string tableName, string schema = "public")
        {
            const string CMD_COLUMN_INFO_FORMAT =
    @"SELECT ""column_name"", ""column_default"", ""data_type"", ""character_maximum_length"", ""is_nullable"", ""ordinal_position"", ""numeric_precision"", ""numeric_scale""
FROM information_schema.""columns""
WHERE TABLE_NAME = @TableName
AND ""table_schema"" = @SchemaName;";

            const string CMD_IS_PRIMARY_KEY_FORMAT =
    @"SELECT ""column_name""
FROM information_schema.""key_column_usage"" kcu
INNER JOIN information_schema.""table_constraints"" tc ON kcu.""constraint_name"" = tc.""constraint_name""
WHERE kcu.""table_name"" = @TableName
AND tc.""constraint_type"" = 'PRIMARY KEY'
AND kcu.""table_schema"" = @SchemaName";

            var list = new ColumnInfoCollection();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            try
            {
                var foreignKeyColumns = connection.GetForeignKeyData(tableName, schema);

                if (!alreadyOpen)
                {
                    connection.Open();
                }

                using var command = new NpgsqlCommand(CMD_COLUMN_INFO_FORMAT, connection);
                command.CommandType = CommandType.Text;

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
                });

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@SchemaName",
                    Value = schema
                });

                using var reader = command.ExecuteReader();
                ColumnInfo columnInfo = null;

                while (reader.Read())
                {
                    columnInfo = new ColumnInfo();

                    if (!reader.IsDBNull(0)) { columnInfo.ColumnName = reader.GetString(0); }

                    columnInfo.DefaultValue = !reader.IsDBNull(1) ? reader.GetString(1) : string.Empty;

                    if (!reader.IsDBNull(3)) { columnInfo.MaximumLength = reader.GetInt64(3); }

                    if (foreignKeyColumns.Contains(columnInfo.ColumnName))
                    {
                        columnInfo.KeyType = KeyType.ForeignKey;
                    }

                    try
                    {
                        string nativeType = reader.GetString(2).ToLowerInvariant();
                        columnInfo.DataTypeNative = nativeType;

                        // https://www.npgsql.org/doc/types/basic.html
                        columnInfo.DataType = nativeType == "bit"
                            ? columnInfo.MaximumLength == 1 ? DbType.Boolean : DbType.Binary
                            : nativeType switch
                            {
                                "bigint" => DbType.Int64,
                                "bigserial" => DbType.Int64,
                                "bit varying" => DbType.Binary,
                                "boolean" => DbType.Boolean,
                                "box" => DbType.Object,
                                "bytea" => DbType.Binary,
                                "char" => DbType.String,
                                "character" => DbType.String,
                                "character varying" => DbType.String,
                                "cid" => DbType.UInt32,
                                "cidr" => DbType.Object,
                                "circle" => DbType.Object,
                                "citext" => DbType.String,
                                "date" => DbType.Date,
                                "double precision" => DbType.Double,
                                "geometry" => DbType.Object,
                                "hstore" => DbType.Object,
                                "inet" => DbType.Object,
                                "integer" => DbType.Int32,
                                "interval" => DbType.Time,
                                "json" => DbType.String,
                                "jsonb" => DbType.String,
                                "line" => DbType.Object,
                                "lseg" => DbType.Object,
                                "macaddr" => DbType.Object,
                                "money" => DbType.Decimal,
                                "name" => DbType.String,
                                "numeric" => DbType.Decimal,
                                "oid" => DbType.UInt32,
                                "oidvector" => DbType.Binary,
                                "path" => DbType.Object,
                                "point" => DbType.Object,
                                "polygon" => DbType.Object,
                                "real" => DbType.Single,
                                "record" => DbType.Binary,
                                "smallint" => DbType.Int16,
                                "smallserial" => DbType.Int16,
                                "serial" => DbType.Int32,
                                "text" => DbType.String,
                                "time without time zone" => DbType.Time,
                                "time with time zone" => DbType.DateTimeOffset,
                                "timestamp without time zone" => DbType.DateTime,
                                "timestamp with time zone" => DbType.DateTimeOffset,
                                "tsquery" => DbType.Object,
                                "tsvector" => DbType.Object,
                                "txid_snapshot" => DbType.Object,
                                "uuid" => DbType.Guid,
                                "xid" => DbType.UInt32,
                                "xml" => DbType.Xml,
                                _ => DbType.Object,
                            };
                    }
                    catch
                    {
                        columnInfo.DataType = DbType.Object;
                    }

                    if (columnInfo.DefaultValue != null &&
                        columnInfo.DefaultValue.Contains("nextval"))
                    {
                        columnInfo.IsAutoIncremented = true;
                        columnInfo.DefaultValue = string.Empty;
                    }

                    if (!reader.IsDBNull(4))
                    {
                        columnInfo.IsNullable = !reader.GetString(4).ToUpperInvariant().Equals("NO");
                    }

                    if (!reader.IsDBNull(5)) { columnInfo.OrdinalPosition = reader.GetInt32(5); }
                    if (!reader.IsDBNull(6)) { columnInfo.Precision = reader.GetInt32(6); }
                    if (!reader.IsDBNull(7)) { columnInfo.Scale = reader.GetInt32(7); }

                    list.Add(columnInfo);
                }
            }
            finally
            {
                if (!alreadyOpen && connection.State != ConnectionState.Closed)
                { connection.Close(); }
            }

            #region Primary Keys

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                command.CommandText = CMD_IS_PRIMARY_KEY_FORMAT;

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
                });

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@SchemaName",
                    Value = schema
                });

                alreadyOpen = connection.State != ConnectionState.Closed;

                if (!alreadyOpen)
                {
                    connection.Open();
                }

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string pkColumn = reader.GetString(0);
                        var match = list[pkColumn];
                        if (match != null)
                        {
                            match.KeyType = KeyType.PrimaryKey;
                        }
                    }
                }

                if (!alreadyOpen)
                {
                    connection.Close();
                }
            }

            #endregion Primary Keys

            return list;
        }

        /// <summary>
        /// Returns the column details for <paramref name="tableName"/> in <paramref name="schema"/> whose names appear in <paramref name="columnNames"/>.
        /// </summary>
        /// <param name="tableName">The table passed to <see cref="GetColumnData(NpgsqlConnection, string, string)"/>.</param>
        /// <param name="columnNames">The column names to keep. Matching uses the default string comparer, which is case-sensitive. Names that are not columns of the table are ignored.</param>
        /// <param name="schema">The schema passed to <see cref="GetColumnData(NpgsqlConnection, string, string)"/>. The default is <c>public</c>.</param>
        /// <returns>
        /// A <see cref="ColumnInfoCollection"/> of the matching columns, in the same order as <see cref="GetColumnData(NpgsqlConnection, string, string)"/>. The collection is empty when nothing matches.
        /// </returns>
        public ColumnInfoCollection GetColumnData(string tableName, IEnumerable<string> columnNames, string schema = "public")
        {
            var filteredColumns = connection
                .GetColumnData(tableName, schema: schema)
                .Where(x => columnNames.Contains(x.ColumnName));

            var collection = new ColumnInfoCollection();
            collection.AddRange(filteredColumns);
            return collection;
        }

        /// <summary>
        /// Returns the schema names in the current database.
        /// </summary>
        /// <returns>
        /// Every <c>nspname</c> from <c>pg_catalog.pg_namespace</c>, ordered by name. The sequence is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally. System schemas stay in the result.
        /// </remarks>
        public IEnumerable<string> GetSchemaNames()
        {
            const string CMD_SELECT_SCHEMA_NAMES = "SELECT nspname FROM pg_catalog.pg_namespace ORDER BY nspname;";
            var schemaNames = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                command.CommandText = CMD_SELECT_SCHEMA_NAMES;

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    schemaNames.Add(reader.GetString(0));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return schemaNames;
        }

        /// <summary>
        /// Returns the database names on this connection's server.
        /// </summary>
        /// <returns>
        /// Every <c>datname</c> from <c>pg_database</c>, ordered by name. The sequence is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally. Template databases stay in the result.
        /// </remarks>
        public IEnumerable<string> GetDatabaseNames()
        {
            const string CMD_SELECT_DATABASE_NAMES = "SELECT datname FROM pg_database ORDER BY datname;";
            var databaseNames = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                command.CommandText = CMD_SELECT_DATABASE_NAMES;

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    databaseNames.Add(reader.GetString(0));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return databaseNames;
        }

        /// <summary>
        /// Returns foreign-key rows for <paramref name="tableName"/> in <paramref name="schema"/>.
        /// </summary>
        /// <param name="tableName">The foreign-key table name to match.</param>
        /// <param name="schema">The schema of the foreign-key table. The default is <c>public</c>.</param>
        /// <returns>
        /// A <see cref="ForeignKeyInfoCollection"/> with one entry per result row. The collection is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// <see cref="ForeignKeyInfo.PrimaryKeyName"/> is always an empty string. Null columns are returned as <see langword="null"/>.
        /// The referenced column is joined by primary-key table name alone.
        /// A referenced table with a composite primary key therefore repeats each foreign-key column once per primary-key column, and a table of the same name in another schema can add further rows.
        /// </remarks>
        public ForeignKeyInfoCollection GetForeignKeyData(string tableName, string schema = "public")
        {
            const string CMD_FOREIGN_KEYS_FORMAT =
    @"SELECT
	FK.""table_name"" AS FK_Table,
    CU.""column_name"" AS FK_Column,
    PK.""table_name"" AS PK_Table,
    PT.""column_name"" AS PK_Column,
    C.""constraint_name"" AS Constraint_Name
FROM information_schema.""referential_constraints"" C
INNER JOIN information_schema.""table_constraints"" FK ON C.""constraint_name"" = FK.""constraint_name""
INNER JOIN information_schema.""table_constraints"" PK ON C.""unique_constraint_name"" = PK.""constraint_name""
INNER JOIN information_schema.""key_column_usage"" CU ON C.""constraint_name"" = CU.""constraint_name""
INNER JOIN
(
    SELECT i1.""table_name"", i2.""column_name""
    FROM information_schema.""table_constraints"" i1
    INNER JOIN information_schema.""key_column_usage"" i2 ON i1.""constraint_name"" = i2.""constraint_name""
    WHERE i1.""constraint_type"" = 'PRIMARY KEY'
) PT ON PT.""table_name"" = PK.""table_name""
WHERE FK.""table_name"" = @TableName
AND FK.""table_schema"" = @SchemaName
ORDER BY 1,2,3,4";

            var foreignKeyData = new ForeignKeyInfoCollection();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = new NpgsqlCommand(CMD_FOREIGN_KEYS_FORMAT, connection))
            {
                command.CommandType = CommandType.Text;

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
                });

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@SchemaName",
                    Value = schema
                });

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    foreignKeyData.Add(new ForeignKeyInfo(
                        reader.IsDBNull(0) ? null : reader.GetString(0),
                        reader.IsDBNull(1) ? null : reader.GetString(1),
                        reader.IsDBNull(2) ? null : reader.GetString(2),
                        reader.IsDBNull(3) ? null : reader.GetString(3),
                        string.Empty,
                        reader.IsDBNull(4) ? null : reader.GetString(4)));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return foreignKeyData;
        }

        /// <summary>
        /// Returns the number of rows in the given schema and table.
        /// </summary>
        /// <param name="schema">The schema that contains the table. The name is quoted with <see cref="NpgsqlCommandBuilder.QuoteIdentifier(string)"/>.</param>
        /// <param name="tableName">The table to count. The name is quoted with <see cref="NpgsqlCommandBuilder.QuoteIdentifier(string)"/>.</param>
        /// <returns>The row count of the quoted table.</returns>
        /// <remarks>
        /// The count is read as a <see cref="long"/> and then cast to <see cref="int"/>, so a value above <see cref="int.MaxValue"/> wraps.
        /// Reading the count opens this connection when it is closed and leaves it open.
        /// </remarks>
        public int GetRowCount(string schema, string tableName)
        {
            using var commandBuilder = new NpgsqlCommandBuilder();
            return (int)connection.ExecuteScalar<long>($"SELECT COUNT(*) FROM {commandBuilder.QuoteIdentifier(schema)}.{commandBuilder.QuoteIdentifier(tableName)}");
        }

        /// <summary>
        /// Returns schema-qualified table names from the current database.
        /// </summary>
        /// <param name="includeViews">
        /// <see langword="true"/> to return every table type. <see langword="false"/>, the default, to return only base tables.
        /// </param>
        /// <param name="excludeSystemSchemas">
        /// <see langword="true"/>, the default, to omit <c>information_schema</c> and <c>pg_catalog</c>. <see langword="false"/> to include those schemas.
        /// </param>
        /// <returns>
        /// Names in the form <c>schema.table</c>, ordered by table name. The sequence is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// When <paramref name="includeViews"/> is <see langword="true"/>, no table-type filter is applied, so views and other table types are included with base tables.
        /// </remarks>
        public IEnumerable<string> GetTableNames(bool includeViews = false, bool excludeSystemSchemas = true)
        {
            string query = includeViews
                ? $@"SELECT CONCAT(table_schema, '.', table_name) AS ""name""
FROM information_schema.tables
{(excludeSystemSchemas ? "WHERE table_schema NOT IN ('information_schema', 'pg_catalog')" : string.Empty)}
ORDER BY table_name"
                : $@"SELECT CONCAT(table_schema, '.', table_name) AS ""name""
FROM information_schema.tables
WHERE table_type = 'BASE TABLE'
{(excludeSystemSchemas ? "AND table_schema NOT IN ('information_schema', 'pg_catalog')" : string.Empty)}
ORDER BY table_name";
            var tables = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                command.CommandText = query;

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    tables.Add(reader.GetString(0));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return tables;
        }

        /// <summary>
        /// Returns table names in <paramref name="schema"/>.
        /// </summary>
        /// <param name="schema">The schema to list.</param>
        /// <param name="includeViews">
        /// <see langword="true"/> to return every table type. <see langword="false"/>, the default, to return only base tables.
        /// </param>
        /// <param name="excludeSystemSchemas">
        /// <see langword="true"/>, the default, to omit <c>information_schema</c> and <c>pg_catalog</c>. <see langword="false"/> to include those schemas.
        /// </param>
        /// <returns>
        /// Unqualified table names, ordered by name. The sequence is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// When <paramref name="includeViews"/> is <see langword="true"/>, no table-type filter is applied.
        /// When <paramref name="excludeSystemSchemas"/> is <see langword="true"/> and <paramref name="schema"/> is <c>information_schema</c> or <c>pg_catalog</c>, the result is empty.
        /// </remarks>
        public IEnumerable<string> GetTableNamesForSchema(string schema, bool includeViews = false, bool excludeSystemSchemas = true)
        {
            string query = includeViews
                ? $@"SELECT table_name
FROM information_schema.tables
WHERE table_schema = @SchemaName
{(excludeSystemSchemas ? "AND table_schema NOT IN ('information_schema', 'pg_catalog')" : string.Empty)}
ORDER BY table_name"
                : $@"SELECT table_name
FROM information_schema.tables
WHERE table_schema = @SchemaName
AND table_type = 'BASE TABLE'
{(excludeSystemSchemas ? "AND table_schema NOT IN ('information_schema', 'pg_catalog')" : string.Empty)}
ORDER BY table_name";
            var tables = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                command.CommandText = query;

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@SchemaName",
                    Value = schema
                });

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    tables.Add(reader.GetString(0));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return tables;
        }

        /// <summary>
        /// Returns schema-qualified view names from the current database.
        /// </summary>
        /// <param name="excludeSystemSchemas">
        /// <see langword="true"/>, the default, to omit <c>information_schema</c> and <c>pg_catalog</c>. <see langword="false"/> to include views in those schemas.
        /// </param>
        /// <returns>
        /// Names in the form <c>schema.view</c>, ordered by view name. The sequence is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// Only rows whose table type is <c>VIEW</c> are returned.
        /// </remarks>
        public IEnumerable<string> GetViewNames(bool excludeSystemSchemas = true)
        {
            string query =
    $@"SELECT CONCAT(table_schema, '.', table_name) AS ""name""
FROM information_schema.tables
WHERE table_type = 'VIEW'
{(excludeSystemSchemas ? "AND table_schema NOT IN ('information_schema', 'pg_catalog')" : string.Empty)}
ORDER BY table_name";

            var views = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                command.CommandText = query;

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    views.Add(reader.GetString(0));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return views;
        }

        /// <summary>
        /// Returns view names in <paramref name="schema"/>.
        /// </summary>
        /// <param name="schema">The schema to list.</param>
        /// <param name="excludeSystemSchemas">
        /// <see langword="true"/>, the default, to omit <c>information_schema</c> and <c>pg_catalog</c>. <see langword="false"/> to include those schemas.
        /// </param>
        /// <returns>
        /// Unqualified view names, ordered by name. The sequence is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// Only rows whose table type is <c>VIEW</c> are returned.
        /// When <paramref name="excludeSystemSchemas"/> is <see langword="true"/> and <paramref name="schema"/> is <c>information_schema</c> or <c>pg_catalog</c>, the result is empty.
        /// </remarks>
        public IEnumerable<string> GetViewNamesForSchema(string schema, bool excludeSystemSchemas = true)
        {
            string query =
    $@"SELECT table_name
FROM information_schema.tables
WHERE table_schema = @SchemaName
AND table_type = 'VIEW'
{(excludeSystemSchemas ? "AND table_schema NOT IN ('information_schema', 'pg_catalog')" : string.Empty)}
ORDER BY table_name";

            var views = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                command.CommandText = query;

                command.Parameters.Add(new NpgsqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@SchemaName",
                    Value = schema
                });

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    views.Add(reader.GetString(0));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return views;
        }
    }
}