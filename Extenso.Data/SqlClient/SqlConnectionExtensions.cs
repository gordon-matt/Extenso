using System.Data;
using System.Reflection;
using Extenso.Collections;
using Extenso.Data.Common;
using Microsoft.Data.SqlClient;

namespace Extenso.Data.SqlClient;

// TODO: Use parameterized queries to prevent the risk of SQL injection attacks. Do the same everywhere else as well..
/// <summary>
/// Provides extension methods for bulk insert and SQL Server schema queries on a <see cref="SqlConnection"/>.
/// </summary>
public static class SqlConnectionExtensions
{
    extension(SqlConnection connection)
    {
        /// <summary>
        /// Copies <paramref name="batch"/> into <paramref name="destinationTableName"/> with <see cref="SqlBulkCopy"/>.
        /// </summary>
        /// <typeparam name="T">The type of each row. Public instance properties become the source columns.</typeparam>
        /// <param name="batch">The rows to insert. They are converted to a <see cref="DataTable"/>, including nullable value types.</param>
        /// <param name="destinationTableName">The destination table name passed to <see cref="SqlBulkCopy.DestinationTableName"/>, including a schema prefix when one is required.</param>
        /// <param name="mappings">
        /// Maps a property name (<c>SourceProperty</c>) to a destination column (<c>DestinationColumn</c>).
        /// When <see langword="null"/> or empty, every public instance property is mapped to a column of the same name.
        /// </param>
        /// <returns>A task that completes when <see cref="SqlBulkCopy.WriteToServerAsync(DataTable)"/> finishes.</returns>
        public async Task BulkInsertAsync<T>(
            IEnumerable<T> batch,
            string destinationTableName,
            IEnumerable<(string SourceProperty, string DestinationColumn)> mappings = null)
        {
            using var bulkCopy = new SqlBulkCopy(connection);
            bulkCopy.DestinationTableName = destinationTableName;

            if (!mappings.IsNullOrEmpty())
            {
                foreach (var (SourceProperty, DestinationColumn) in mappings)
                {
                    bulkCopy.ColumnMappings.Add(SourceProperty, DestinationColumn);
                }
            }
            else
            {
                var propertyNames = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(x => x.Name);
                foreach (string propertyName in propertyNames)
                {
                    bulkCopy.ColumnMappings.Add(propertyName, propertyName);
                }
            }

            await bulkCopy.WriteToServerAsync(batch.ToDataTable(convertNullableTypes: true));
        }

        /// <summary>
        /// Reads column metadata for <paramref name="schema"/>.<paramref name="tableName"/> from <c>INFORMATION_SCHEMA.COLUMNS</c>.
        /// </summary>
        /// <param name="tableName">The table name passed to the <c>@TableName</c> parameter.</param>
        /// <param name="schema">The schema name passed to the <c>@SchemaName</c> parameter. The default is <c>dbo</c>.</param>
        /// <returns>
        /// One <see cref="ColumnInfo"/> per column, including nullability, length, precision, scale, identity, and key type.
        /// </returns>
        /// <remarks>
        /// <para>A column that is a foreign key is marked <see cref="KeyType.ForeignKey"/>, then overwritten with <see cref="KeyType.PrimaryKey"/> when it is also a primary key.</para>
        /// <para>A native type that cannot be parsed as a <see cref="SqlDbType"/> is stored as <see cref="DbType.Object"/>.</para>
        /// <para>Opens the connection when it is closed, and closes it again only if this method opened it.</para>
        /// </remarks>
        public ColumnInfoCollection GetColumnData(string tableName, string schema = "dbo")
        {
            const string CMD_COLUMN_INFO_FORMAT =
    @"SELECT
    COLUMN_NAME,
    COLUMN_DEFAULT,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE,
    ORDINAL_POSITION,
    NUMERIC_PRECISION,
    NUMERIC_SCALE,
    COLUMNPROPERTY(object_id(TABLE_SCHEMA + '.' + TABLE_NAME), COLUMN_NAME, 'IsIdentity') AS 'IsIdentity'
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = @TableName
AND TABLE_SCHEMA = @SchemaName";

            const string CMD_IS_PRIMARY_KEY_FORMAT =
    @"SELECT CU.COLUMN_NAME
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS T, INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE CU
WHERE CU.CONSTRAINT_NAME = T.Constraint_Name
AND CU.TABLE_NAME = T.TABLE_NAME
AND T.CONSTRAINT_TYPE = 'PRIMARY KEY'
AND CU.TABLE_NAME = @TableName
AND T.CONSTRAINT_SCHEMA = @SchemaName";

            var list = new ColumnInfoCollection();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            try
            {
                var foreignKeyColumns = connection.GetForeignKeyData(tableName, schema);

                if (!alreadyOpen)
                {
                    connection.Open();
                }

                using var command = new SqlCommand(CMD_COLUMN_INFO_FORMAT, connection);
                command.CommandType = CommandType.Text;

                command.Parameters.Add(new SqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
                });

                command.Parameters.Add(new SqlParameter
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

                    if (!reader.IsDBNull(0))
                    { columnInfo.ColumnName = reader.GetString(0); }

                    columnInfo.DefaultValue = !reader.IsDBNull(1) ? reader.GetString(1) : string.Empty;

                    if (foreignKeyColumns.Contains(columnInfo.ColumnName))
                    {
                        columnInfo.KeyType = KeyType.ForeignKey;
                    }

                    //else
                    //{
                    try
                    {
                        string type = reader.GetString(2);
                        columnInfo.DataTypeNative = type;
                        columnInfo.DataType = DataTypeConvertor.GetDbType(type.ToEnum<SqlDbType>(true));
                    }
                    catch (ArgumentNullException)
                    {
                        columnInfo.DataType = DbType.Object;
                    }
                    catch (ArgumentException)
                    {
                        columnInfo.DataType = DbType.Object;
                    }

                    //}

                    if (!reader.IsDBNull(3))
                    { columnInfo.MaximumLength = reader.GetInt32(3); }

                    if (!reader.IsDBNull(4))
                    {
                        columnInfo.IsNullable = !reader.GetString(4).ToUpperInvariant().Equals("NO");
                    }

                    if (!reader.IsDBNull(5))
                    { columnInfo.OrdinalPosition = reader.GetInt32(5); }

                    if (!reader.IsDBNull(6))
                    { columnInfo.Precision = reader.GetByte(6); }

                    if (!reader.IsDBNull(7))
                    { columnInfo.Scale = reader.GetInt32(7); }

                    if (!reader.IsDBNull(8))
                    { columnInfo.IsAutoIncremented = reader.GetInt32(8) == 1; }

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

                command.Parameters.Add(new SqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
                });

                command.Parameters.Add(new SqlParameter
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
        /// Reads column metadata for <paramref name="tableName"/> and returns only the columns named in <paramref name="columnNames"/>.
        /// </summary>
        /// <param name="tableName">The table name.</param>
        /// <param name="columnNames">The column names to keep. Comparison is the default string comparison, which is ordinal and case-sensitive.</param>
        /// <param name="schema">The schema name. The default is <c>dbo</c>.</param>
        /// <returns>The matching columns, in the order returned by the schema query.</returns>
        public ColumnInfoCollection GetColumnData(string tableName, IEnumerable<string> columnNames, string schema = "dbo")
        {
            var filteredColumns = connection
                .GetColumnData(tableName, schema)
                .Where(x => columnNames.Contains(x.ColumnName));

            var collection = new ColumnInfoCollection();
            collection.AddRange(filteredColumns);
            return collection;
        }

        /// <summary>
        /// Gets schema names from <c>sys.schemas</c> whose <c>schema_id</c> is less than 1000, ordered by name.
        /// </summary>
        /// <returns>The schema names. Built-in high-id schemas are omitted.</returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it.</remarks>
        public IEnumerable<string> GetSchemaNames()
        {
            const string CMD_SELECT_SCHEMA_NAMES =
    @"SELECT s.[name] as [Name]
FROM sys.schemas S
WHERE [schema_id] < 1000
ORDER BY S.[name]";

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
        /// Gets database names from <c>sys.databases</c>, ordered by name.
        /// </summary>
        /// <returns>The database names visible to this connection.</returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it.</remarks>
        public IEnumerable<string> GetDatabaseNames()
        {
            const string CMD_SELECT_DATABASE_NAMES = "SELECT NAME FROM SYS.DATABASES ORDER BY NAME";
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
        /// Reads the foreign keys of <paramref name="schema"/>.<paramref name="tableName"/> from <c>INFORMATION_SCHEMA</c>.
        /// </summary>
        /// <param name="tableName">The referencing table name. Foreign keys that point at this table from other tables are not returned.</param>
        /// <param name="schema">The foreign-key constraint schema. The default is <c>dbo</c>.</param>
        /// <returns>
        /// One <see cref="ForeignKeyInfo"/> per foreign-key column. <see cref="ForeignKeyInfo.PrimaryKeyName"/> is empty because the query does not select it.
        /// <see cref="ForeignKeyInfo.ForeignKeyName"/> is the constraint name.
        /// </returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it.</remarks>
        public ForeignKeyInfoCollection GetForeignKeyData(string tableName, string schema = "dbo")
        {
            const string CMD_FOREIGN_KEYS_FORMAT =
    @"SELECT FK_Table = FK.TABLE_NAME,
    FK_Column = CU.COLUMN_NAME,
	PK_Table = PK.TABLE_NAME,
    PK_Column = PT.COLUMN_NAME,
	Constraint_Name = C.CONSTRAINT_NAME
FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C
INNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME
INNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME
INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME
INNER JOIN
(
	SELECT i1.TABLE_NAME, i2.COLUMN_NAME
	FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1
	INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON
		i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME
	WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'
) PT ON PT.TABLE_NAME = PK.TABLE_NAME
WHERE FK.TABLE_NAME = @TableName
AND C.CONSTRAINT_SCHEMA = @SchemaName
ORDER BY 1,2,3,4";

            var foreignKeyData = new ForeignKeyInfoCollection();
            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = new SqlCommand(CMD_FOREIGN_KEYS_FORMAT, connection))
            {
                command.CommandType = CommandType.Text;

                command.Parameters.Add(new SqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
                });

                command.Parameters.Add(new SqlParameter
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
        /// Returns <c>COUNT(*)</c> for <paramref name="schema"/>.<paramref name="tableName"/>.
        /// </summary>
        /// <param name="schema">The schema name. It is quoted with <see cref="SqlCommandBuilder.QuoteIdentifier(string)"/>.</param>
        /// <param name="tableName">The table name. It is quoted with <see cref="SqlCommandBuilder.QuoteIdentifier(string)"/>.</param>
        /// <returns>The number of rows.</returns>
        /// <remarks>Uses <see cref="DbConnectionExtensions"/>, which opens a closed connection and leaves it open.</remarks>
        public int GetRowCount(string schema, string tableName)
        {
            using var commandBuilder = new SqlCommandBuilder();
            return connection.ExecuteScalar($"SELECT COUNT(*) FROM {commandBuilder.QuoteIdentifier(schema)}.{commandBuilder.QuoteIdentifier(tableName)}");
        }

        /// <summary>
        /// Gets table names for every schema in <paramref name="databaseName"/>, qualified as <c>schema.name</c>.
        /// </summary>
        /// <param name="databaseName">The database selected with <c>USE</c>. When <see langword="null"/> or empty, the connection's current database is used.</param>
        /// <param name="includeViews"><see langword="true"/> to include views in the same list. <c>sysdiagrams</c> is always excluded.</param>
        /// <returns>The table names, ordered by name. View names are included only when <paramref name="includeViews"/> is <see langword="true"/>.</returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it. <c>USE</c> changes the connection's current database.</remarks>
        public IEnumerable<string> GetTableNames(string databaseName = null, bool includeViews = false)
        {
            if (string.IsNullOrEmpty(databaseName))
            {
                databaseName = connection.Database;
            }

            using var commandBuilder = new SqlCommandBuilder();

            string query = includeViews
                ? $@"USE {commandBuilder.QuoteIdentifier(databaseName)};
SELECT CONCAT(SCHEMA_NAME([schema_id]),'.', [name]) AS [name]
FROM sys.Tables
WHERE [name] <> 'sysdiagrams'
UNION
SELECT CONCAT(SCHEMA_NAME([schema_id]),'.', [name]) AS [name]
FROM sys.Views
WHERE [name] <> 'sysdiagrams'
ORDER BY [name]"
                : $@"USE {commandBuilder.QuoteIdentifier(databaseName)};
SELECT CONCAT(SCHEMA_NAME([schema_id]),'.', [name]) AS [name]
FROM sys.Tables
WHERE [name] <> 'sysdiagrams'
ORDER BY [name]";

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
        /// Gets unqualified table names in <paramref name="schema"/>.
        /// </summary>
        /// <param name="schema">The schema compared with <c>SCHEMA_NAME(schema_id)</c>. The value is passed as a parameter.</param>
        /// <param name="databaseName">The database selected with <c>USE</c>. When <see langword="null"/> or empty, the connection's current database is used.</param>
        /// <param name="includeViews"><see langword="true"/> to include views. <c>sysdiagrams</c> is always excluded.</param>
        /// <returns>The table names, without a schema prefix, ordered by name.</returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it. <c>USE</c> changes the connection's current database.</remarks>
        public IEnumerable<string> GetTableNamesForSchema(string schema, string databaseName = null, bool includeViews = false)
        {
            if (string.IsNullOrEmpty(databaseName))
            {
                databaseName = connection.Database;
            }

            using var commandBuilder = new SqlCommandBuilder();

            string query = includeViews
                ? $@"USE {commandBuilder.QuoteIdentifier(databaseName)};
SELECT [name]
FROM sys.Tables
WHERE [name] <> 'sysdiagrams'
AND SCHEMA_NAME([schema_id]) = @SchemaName
UNION
SELECT [name]
FROM sys.Views
WHERE [name] <> 'sysdiagrams'
AND SCHEMA_NAME([schema_id]) = @SchemaName
ORDER BY [name]"
                : $@"USE {commandBuilder.QuoteIdentifier(databaseName)};
SELECT [name]
FROM sys.Tables
WHERE [name] <> 'sysdiagrams'
AND SCHEMA_NAME([schema_id]) = @SchemaName
ORDER BY [name]";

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

                command.Parameters.Add(new SqlParameter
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
        /// Gets view names for every schema in <paramref name="databaseName"/>, qualified as <c>schema.name</c>.
        /// </summary>
        /// <param name="databaseName">The database selected with <c>USE</c>. When <see langword="null"/> or empty, the connection's current database is used.</param>
        /// <returns>The view names, ordered by name. <c>sysdiagrams</c> is excluded.</returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it. <c>USE</c> changes the connection's current database.</remarks>
        public IEnumerable<string> GetViewNames(string databaseName = null)
        {
            if (string.IsNullOrEmpty(databaseName))
            {
                databaseName = connection.Database;
            }

            using var commandBuilder = new SqlCommandBuilder();

            string query =
    $@"USE {commandBuilder.QuoteIdentifier(databaseName)};
SELECT CONCAT(SCHEMA_NAME([schema_id]),'.', [name]) AS [name]
FROM sys.Views
WHERE [name] <> 'sysdiagrams'
ORDER BY [name]";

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
        /// Gets unqualified view names in <paramref name="schema"/>.
        /// </summary>
        /// <param name="schema">The schema compared with <c>SCHEMA_NAME(schema_id)</c>. The value is passed as a parameter.</param>
        /// <param name="databaseName">The database selected with <c>USE</c>. When <see langword="null"/> or empty, the connection's current database is used.</param>
        /// <returns>The view names, without a schema prefix, ordered by name. <c>sysdiagrams</c> is excluded.</returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it. <c>USE</c> changes the connection's current database.</remarks>
        public IEnumerable<string> GetViewNamesForSchema(string schema, string databaseName = null)
        {
            if (string.IsNullOrEmpty(databaseName))
            {
                databaseName = connection.Database;
            }

            using var commandBuilder = new SqlCommandBuilder();

            string query =
    $@"USE {commandBuilder.QuoteIdentifier(databaseName)};
SELECT [name]
FROM sys.Views
WHERE [name] <> 'sysdiagrams'
AND SCHEMA_NAME([schema_id]) = @SchemaName
ORDER BY [name]";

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

                command.Parameters.Add(new SqlParameter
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