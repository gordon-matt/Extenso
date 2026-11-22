using System.Data;
using Extenso.Data.Common;
using MySql.Data.MySqlClient;

namespace Extenso.Data.MySql;

/// <summary>
/// Provides extension methods that read schema information and row counts from a <see cref="MySqlConnection"/>.
/// </summary>
public static class MySqlConnectionExtensions
{
    extension(MySqlConnection connection)
    {
        /// <summary>
        /// Returns column details for <paramref name="tableName"/> in this connection's database, including nullability, length, numeric precision, key role, and a mapped <see cref="DbType"/>.
        /// </summary>
        /// <param name="tableName">The table whose columns are read from <c>INFORMATION_SCHEMA.COLUMNS</c>.</param>
        /// <returns>
        /// A <see cref="ColumnInfoCollection"/> with one entry per column returned for this connection's database and <paramref name="tableName"/>. The collection is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// <para>
        /// The column query and the primary-key query each open this connection when it is closed.
        /// The column query closes it again when this method opened it, including when that query fails.
        /// The primary-key query closes it only when that query returns normally.
        /// </para>
        /// <para>
        /// A null column default is stored as an empty string.
        /// <see cref="ColumnInfo.IsNullable"/> is <see langword="false"/> when <c>IS_NULLABLE</c> is <c>NO</c> or null, and <see langword="true"/> otherwise.
        /// Ordinal position, precision, and scale stay 0 when the schema value is null.
        /// A column whose name is returned by <see cref="GetForeignKeyData(MySqlConnection, string)"/> is marked <see cref="KeyType.ForeignKey"/> unless the primary-key query then marks it <see cref="KeyType.PrimaryKey"/>.
        /// That query matches <paramref name="tableName"/> in every database and includes unique-key columns, so those columns are marked <see cref="KeyType.ForeignKey"/> too.
        /// </para>
        /// <para>
        /// The native type name is the <c>COLUMN_TYPE</c> text before any opening parenthesis, compared in lower case.
        /// A <c>char</c> column whose maximum length is 36 is reported as <see cref="DbType.Guid"/>.
        /// A <c>bit</c> column is reported as <see cref="DbType.Boolean"/> when <see cref="ColumnInfo.MaximumLength"/> is 1, and as <see cref="DbType.Int64"/> otherwise.
        /// That length is copied from <c>CHARACTER_MAXIMUM_LENGTH</c>. When the schema value is null, the length stays 0 and the column is reported as <see cref="DbType.Int64"/>.
        /// <c>mediumint unsigned</c> is reported as <see cref="DbType.Int32"/>. <c>double unsigned</c> and <c>float unsigned</c> are reported as <see cref="DbType.Decimal"/>.
        /// An unrecognized type name is reported as <see cref="DbType.Object"/>.
        /// <see cref="ArgumentNullException"/> and <see cref="ArgumentException"/> thrown while mapping the native type are caught, and that column is also reported as <see cref="DbType.Object"/>.
        /// </para>
        /// <para>
        /// The primary-key query ignores <paramref name="tableName"/> and this connection's database.
        /// It always reads primary-key column names from the <c>airport</c> table in the <c>HotelOffer</c> schema, and any column of <paramref name="tableName"/> with one of those names is marked <see cref="KeyType.PrimaryKey"/>.
        /// </para>
        /// </remarks>
        public ColumnInfoCollection GetColumnData(string tableName)
        {
            const string CMD_COLUMN_INFO_FORMAT =
    @"SELECT
	`COLUMN_NAME`,
    `COLUMN_DEFAULT`,
    `COLUMN_TYPE`,
    `CHARACTER_MAXIMUM_LENGTH`,
    `IS_NULLABLE`,
    `ORDINAL_POSITION`,
    `NUMERIC_PRECISION`,
    `NUMERIC_SCALE`
FROM `INFORMATION_SCHEMA`.`COLUMNS`
WHERE `TABLE_SCHEMA` = @DatabaseName
AND `TABLE_NAME` = @TableName;";

            const string CMD_IS_PRIMARY_KEY_FORMAT =
    @"SELECT `COLUMN_NAME`
FROM `INFORMATION_SCHEMA`.`COLUMNS`
WHERE `TABLE_SCHEMA` = 'HotelOffer'
AND `TABLE_NAME` = 'airport'
AND `COLUMN_KEY` = 'PRI';";

            var list = new ColumnInfoCollection();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            try
            {
                var foreignKeyColumns = connection.GetForeignKeyData(tableName);

                if (!alreadyOpen)
                {
                    connection.Open();
                }

                using var command = new MySqlCommand(CMD_COLUMN_INFO_FORMAT, connection);
                command.CommandType = CommandType.Text;

                command.Parameters.Add(new MySqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@DatabaseName",
                    Value = connection.Database
                });

                command.Parameters.Add(new MySqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
                });

                using var reader = command.ExecuteReader();
                ColumnInfo columnInfo = null;

                while (reader.Read())
                {
                    columnInfo = new ColumnInfo();

                    if (!reader.IsDBNull(0)) { columnInfo.ColumnName = reader.GetString(0); }

                    columnInfo.DefaultValue = !reader.IsDBNull(1) ? reader.GetString(1) : string.Empty;

                    if (foreignKeyColumns.Contains(columnInfo.ColumnName))
                    {
                        columnInfo.KeyType = KeyType.ForeignKey;
                    }

                    if (!reader.IsDBNull(3)) { columnInfo.MaximumLength = reader.GetInt64(3); }

                    try
                    {
                        // Based on: https://www.devart.com/dotconnect/mysql/docs/datatypemapping.html
                        string nativeType = reader.GetString(2).ToLowerInvariant();
                        if (nativeType.Contains('('))
                        {
                            nativeType = nativeType.LeftOf('(');
                        }

                        columnInfo.DataTypeNative = nativeType;

                        switch (nativeType)
                        {
                            case "bigint unsigned": columnInfo.DataType = DbType.UInt64; break;
                            case "bigint": columnInfo.DataType = DbType.Int64; break;

                            case "bit":
                                {
                                    // TODO: This won't work. Because that is for character max length. We need to add 2 properties to
                                    //  ColumnInfo object: "NumericPrecision" and "NumericScale" to be used for numerical data types
                                    columnInfo.DataType = columnInfo.MaximumLength == 1 ? DbType.Boolean : DbType.Int64;
                                }
                                break;

                            case "bool": columnInfo.DataType = DbType.Boolean; break;
                            case "boolean": columnInfo.DataType = DbType.Boolean; break;

                            case "char":
                                {
                                    if (columnInfo.MaximumLength == 36)
                                    {
                                        // This might not be a Guid, but most likely (99% sure) it will be
                                        columnInfo.DataType = DbType.Guid;
                                    }
                                    else
                                    {
                                        columnInfo.DataType = DbType.String;
                                    }
                                }
                                break;

                            case "binary": columnInfo.DataType = DbType.Binary; break;
                            case "blob": columnInfo.DataType = DbType.Binary; break;
                            case "char byte": columnInfo.DataType = DbType.Binary; break;
                            case "character varying": columnInfo.DataType = DbType.String; break;
                            case "date": columnInfo.DataType = DbType.Date; break;
                            case "datetime": columnInfo.DataType = DbType.DateTime; break;
                            case "datetimeoffset": columnInfo.DataType = DbType.DateTimeOffset; break;
                            case "dec": columnInfo.DataType = DbType.Decimal; break;
                            case "decimal": columnInfo.DataType = DbType.Decimal; break;
                            case "double unsigned": columnInfo.DataType = DbType.Decimal; break; // Deprecated
                            case "double": columnInfo.DataType = DbType.Double; break;
                            case "enum": columnInfo.DataType = DbType.String; break;
                            case "fixed": columnInfo.DataType = DbType.Decimal; break;
                            case "float unsigned": columnInfo.DataType = DbType.Decimal; break; // Deprecated
                            case "float": columnInfo.DataType = DbType.Single; break;
                            case "geometry": columnInfo.DataType = DbType.Object; break;
                            case "int unsigned": columnInfo.DataType = DbType.UInt32; break;
                            case "int": columnInfo.DataType = DbType.Int32; break;
                            case "integer unsigned": columnInfo.DataType = DbType.UInt32; break;
                            case "integer": columnInfo.DataType = DbType.Int32; break;
                            case "json": columnInfo.DataType = DbType.String; break;
                            case "longblob": columnInfo.DataType = DbType.Binary; break;
                            case "longtext": columnInfo.DataType = DbType.String; break;
                            case "mediumblob": columnInfo.DataType = DbType.Binary; break;
                            case "mediumint": columnInfo.DataType = DbType.Int32; break;
                            case "mediumint unsigned": columnInfo.DataType = DbType.Int32; break;
                            case "mediumtext": columnInfo.DataType = DbType.String; break;
                            case "national char": columnInfo.DataType = DbType.String; break;
                            case "national varchar": columnInfo.DataType = DbType.String; break;
                            case "nchar": columnInfo.DataType = DbType.String; break;
                            case "newdate": columnInfo.DataType = DbType.DateTime; break;
                            case "newdecimal": columnInfo.DataType = DbType.Decimal; break;
                            case "numeric": columnInfo.DataType = DbType.Decimal; break;
                            case "nvarchar": columnInfo.DataType = DbType.String; break;
                            case "real": columnInfo.DataType = DbType.Double; break;
                            case "serial": columnInfo.DataType = DbType.Decimal; break;
                            case "set": columnInfo.DataType = DbType.String; break;
                            case "smallint unsigned": columnInfo.DataType = DbType.UInt16; break;
                            case "smallint": columnInfo.DataType = DbType.Int16; break;
                            case "text": columnInfo.DataType = DbType.String; break;
                            case "time": columnInfo.DataType = DbType.Time; break;
                            case "timestamp": columnInfo.DataType = DbType.DateTime; break;
                            case "tinyblob": columnInfo.DataType = DbType.Binary; break;
                            case "tinyint unsigned": columnInfo.DataType = DbType.Byte; break;
                            case "tinyint": columnInfo.DataType = DbType.SByte; break;
                            case "tinytext": columnInfo.DataType = DbType.String; break;
                            case "varbinary": columnInfo.DataType = DbType.Binary; break;
                            case "varchar": columnInfo.DataType = DbType.String; break;
                            case "varstring": columnInfo.DataType = DbType.String; break;
                            case "year": columnInfo.DataType = DbType.Int16; break;
                            default: columnInfo.DataType = DbType.Object; break;
                        }

                        //columnInfo.DataType = DataTypeConvertor.GetSystemType(reader.GetString(2).ToEnum<SqlDbType>(true));
                    }
                    catch (ArgumentNullException)
                    {
                        columnInfo.DataType = DbType.Object;
                    }
                    catch (ArgumentException)
                    {
                        columnInfo.DataType = DbType.Object;
                    }

                    if (!reader.IsDBNull(4))
                    {
                        columnInfo.IsNullable = !reader.GetString(4).ToUpperInvariant().Equals("NO");
                    }

                    if (!reader.IsDBNull(5))
                    { columnInfo.OrdinalPosition = reader.GetInt32(5); }

                    if (!reader.IsDBNull(6))
                    { columnInfo.Precision = reader.GetInt32(6); }

                    if (!reader.IsDBNull(7))
                    { columnInfo.Scale = reader.GetInt32(7); }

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

                command.Parameters.Add(new MySqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@DatabaseName",
                    Value = connection.Database
                });

                command.Parameters.Add(new MySqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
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
        /// Returns the column details for <paramref name="tableName"/> whose names appear in <paramref name="columnNames"/>.
        /// </summary>
        /// <param name="tableName">The table passed to <see cref="GetColumnData(MySqlConnection, string)"/>.</param>
        /// <param name="columnNames">The column names to keep. Matching uses the default string comparer, which is case-sensitive. Names that are not columns of the table are ignored.</param>
        /// <returns>
        /// A <see cref="ColumnInfoCollection"/> of the matching columns, in the same order as <see cref="GetColumnData(MySqlConnection, string)"/>. The collection is empty when nothing matches.
        /// </returns>
        public ColumnInfoCollection GetColumnData(string tableName, IEnumerable<string> columnNames)
        {
            var data = from x in connection.GetColumnData(tableName)
                       where columnNames.Contains(x.ColumnName)
                       select x;

            var collection = new ColumnInfoCollection();
            collection.AddRange(data);
            return collection;
        }

        /// <summary>
        /// Returns the database names from <c>SHOW DATABASES</c> on this connection.
        /// </summary>
        /// <returns>
        /// Every database name the server returns for this account. The sequence is empty when the command returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally. System schemas stay in the result.
        /// </remarks>
        public IEnumerable<string> GetDatabaseNames()
        {
            const string CMD_SELECT_DATABASE_NAMES = "SHOW DATABASES;";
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
        /// Returns key-column rows for <paramref name="tableName"/> from <c>INFORMATION_SCHEMA.KEY_COLUMN_USAGE</c>.
        /// </summary>
        /// <param name="tableName">The table name to match. Every database on the server is searched.</param>
        /// <returns>
        /// A <see cref="ForeignKeyInfoCollection"/> with one entry per matching row. The collection is empty when the query returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// Rows whose constraint name is <c>PRIMARY</c> are omitted. Other constraints, including unique keys that do not reference another table, are included.
        /// <see cref="ForeignKeyInfo.PrimaryKeyName"/> is always an empty string, and null schema values are returned as <see langword="null"/>.
        /// </remarks>
        public ForeignKeyInfoCollection GetForeignKeyData(string tableName)
        {
            const string CMD_FOREIGN_KEYS_FORMAT =
    @"SELECT
	TABLE_NAME AS FK_Table,
    COLUMN_NAME AS FK_Column,
    REFERENCED_TABLE_NAME AS PK_Table,
    REFERENCED_COLUMN_NAME AS PK_Column,
    CONSTRAINT_NAME AS Constraint_Name
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_NAME = @TableName
AND CONSTRAINT_NAME <> 'PRIMARY';";

            var foreignKeyData = new ForeignKeyInfoCollection();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = new MySqlCommand(CMD_FOREIGN_KEYS_FORMAT, connection))
            {
                command.CommandType = CommandType.Text;
                command.Parameters.Add(new MySqlParameter
                {
                    Direction = ParameterDirection.Input,
                    DbType = DbType.String,
                    ParameterName = "@TableName",
                    Value = tableName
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
        /// Returns the number of rows in <paramref name="tableName"/>.
        /// </summary>
        /// <param name="tableName">The table to count. The name is quoted with <see cref="MySqlCommandBuilder.QuoteIdentifier(string)"/> and embedded in <c>SELECT COUNT(*)</c>.</param>
        /// <returns>The row count of <paramref name="tableName"/>.</returns>
        /// <remarks>
        /// The count is read as a <see cref="long"/> and then cast to <see cref="int"/>, so a value above <see cref="int.MaxValue"/> wraps.
        /// Reading the count opens this connection when it is closed and leaves it open.
        /// </remarks>
        public int GetRowCount(string tableName)
        {
            using var commandBuilder = new MySqlCommandBuilder();
            return (int)connection.ExecuteScalar<long>($"SELECT COUNT(*) FROM {commandBuilder.QuoteIdentifier(tableName)}");
        }

        /// <summary>
        /// Returns table names from this connection's current database.
        /// </summary>
        /// <param name="includeViews">
        /// <see langword="true"/> to include views with base tables. <see langword="false"/>, the default, to return only base tables.
        /// </param>
        /// <returns>
        /// The table names from <see cref="MySqlConnection.Database"/>. An empty sequence when that database name is <see langword="null"/> or empty.
        /// </returns>
        /// <remarks>
        /// When the database name is present, this calls <see cref="GetTableNames(MySqlConnection, string, bool)"/>. That method runs <c>USE</c> against the database.
        /// </remarks>
        public IEnumerable<string> GetTableNames(bool includeViews = false) =>
            !string.IsNullOrEmpty(connection.Database) ? connection.GetTableNames(connection.Database, includeViews) : [];

        /// <summary>
        /// Returns table names in <paramref name="databaseName"/>.
        /// </summary>
        /// <param name="databaseName">The database to list. The name is quoted with <see cref="MySqlCommandBuilder.QuoteIdentifier(string)"/> and used in <c>USE</c> and <c>SHOW FULL TABLES</c>.</param>
        /// <param name="includeViews">
        /// <see langword="true"/> to return every table and view that <c>SHOW FULL TABLES</c> reports. <see langword="false"/>, the default, to return only rows whose table type is <c>BASE TABLE</c>.
        /// </param>
        /// <returns>
        /// The names from the first column of the result. The sequence is empty when the command returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// The command begins with <c>USE</c>. When this connection is already open, later commands on it use <paramref name="databaseName"/> as the current database.
        /// </remarks>
        public IEnumerable<string> GetTableNames(string databaseName, bool includeViews = false)
        {
            using var commandBuilder = new MySqlCommandBuilder();
            string query = includeViews
                ? $@"USE {commandBuilder.QuoteIdentifier(databaseName)}; SHOW FULL TABLES IN {commandBuilder.QuoteIdentifier(databaseName)};"
                : $@"USE {commandBuilder.QuoteIdentifier(databaseName)}; SHOW FULL TABLES IN {commandBuilder.QuoteIdentifier(databaseName)} WHERE TABLE_TYPE LIKE 'BASE TABLE';";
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
        /// Returns view names from this connection's current database.
        /// </summary>
        /// <returns>
        /// The view names from <see cref="MySqlConnection.Database"/>. An empty sequence when that database name is <see langword="null"/> or empty.
        /// </returns>
        /// <remarks>
        /// When the database name is present, this calls <see cref="GetViewNames(MySqlConnection, string)"/>. That method runs <c>USE</c> against the database.
        /// </remarks>
        public IEnumerable<string> GetViewNames() =>
            !string.IsNullOrEmpty(connection.Database) ? connection.GetViewNames(connection.Database) : [];

        /// <summary>
        /// Returns view names in <paramref name="databaseName"/>.
        /// </summary>
        /// <param name="databaseName">The database to list. The name is quoted with <see cref="MySqlCommandBuilder.QuoteIdentifier(string)"/> and used in <c>USE</c> and <c>SHOW FULL TABLES</c>.</param>
        /// <returns>
        /// The names from the first column of the result. The sequence is empty when the command returns no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// Only rows whose table type is <c>VIEW</c> are returned.
        /// The command begins with <c>USE</c>. When this connection is already open, later commands on it use <paramref name="databaseName"/> as the current database.
        /// </remarks>
        public IEnumerable<string> GetViewNames(string databaseName)
        {
            var tables = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.Text;
                using var commandBuilder = new MySqlCommandBuilder();
                command.CommandText = $@"USE {commandBuilder.QuoteIdentifier(databaseName)}; SHOW FULL TABLES IN {commandBuilder.QuoteIdentifier(databaseName)} WHERE TABLE_TYPE LIKE 'VIEW';";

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
    }
}