using System.Data;
using System.Data.OleDb;
using Extenso.Data.Common;

namespace Extenso.Data.OleDb;

/// <summary>
/// Provides extension methods that read schema information and row counts from an <see cref="OleDbConnection"/>.
/// </summary>
public static class OleDbConnectionExtensions
{
    extension(OleDbConnection connection)
    {
        /// <summary>
        /// Returns column details for <paramref name="tableName"/>, including nullability, length, numeric precision, defaults, key role, and autoincrement.
        /// </summary>
        /// <param name="tableName">The table name passed to the OLE DB column and primary-key schema rowsets, and inserted between square brackets in <c>SELECT *</c>.</param>
        /// <returns>
        /// A <see cref="ColumnInfoCollection"/> with one entry per column row. The collection is empty when the column schema has no rows.
        /// </returns>
        /// <remarks>
        /// <para>
        /// Opens this connection when it is closed. When this method opened it, the connection is closed after the schema rowsets and the key-info reader have been filled, before the rows are turned into <see cref="ColumnInfo"/> values.
        /// Catalog and schema restrictions are left unset, so columns and keys for the same table name in any catalog or schema are included.
        /// A null column or primary-key schema rowset fails the call. A null foreign-key schema rowset skips foreign-key marking.
        /// </para>
        /// <para>
        /// <see cref="ColumnInfo.DataType"/> comes from <see cref="OleDbTypeConverter.ToDbType(OleDbType)"/>.
        /// <see cref="ColumnInfo.DataTypeNative"/> is the <see cref="OleDbType"/> name, or the numeric value when the provider type is not a named member.
        /// A primary-key name match is case-insensitive. A foreign-key match is applied only when the column is not already a primary key.
        /// Autoincrement is taken from the key-info schema row with the same base table and column name, using a case-insensitive comparison.
        /// When no such row exists, <see cref="ColumnInfo.IsAutoIncremented"/> stays <see langword="false"/>.
        /// Maximum length, precision, and scale are set only when the schema value is present; otherwise they stay 0.
        /// A default is copied only when the column has one.
        /// </para>
        /// </remarks>
        /// <exception cref="InvalidOperationException">The provider's <c>DATA_TYPE</c> value has no entry in <see cref="OleDbTypeConverter"/>.</exception>
        public ColumnInfoCollection GetColumnData(string tableName)
        {
            var columnData = new ColumnInfoCollection();

            object[] restrictions = new object[] { null, null, tableName };
            object[] foreignKeyRestrictions = new object[] { null, null, null, null, null, tableName };

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using var columnsSchema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, restrictions);
            using var primaryKeySchema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Primary_Keys, restrictions);
            using var foreignKeySchema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Foreign_Keys, foreignKeyRestrictions);

            using var command = connection.CreateCommand();
            command.CommandType = CommandType.Text;
            command.CommandText = $"SELECT * FROM [{tableName}]";
            using var reader = command.ExecuteReader(CommandBehavior.KeyInfo);
            using var schema = reader.GetSchemaTable();

            if (!alreadyOpen)
            {
                connection.Close();
            }

            foreach (DataRow row in columnsSchema.Rows)
            {
                var dataType = (OleDbType)row.Field<int>("DATA_TYPE");

                var columnInfo = new ColumnInfo
                {
                    ColumnName = row.Field<string>("COLUMN_NAME"),
                    DataType = OleDbTypeConverter.ToDbType(dataType),
                    DataTypeNative = dataType.ToString(),
                    IsNullable = row.Field<bool>("IS_NULLABLE")
                };

                if (row["CHARACTER_MAXIMUM_LENGTH"] != DBNull.Value)
                {
                    columnInfo.MaximumLength = row.Field<long>("CHARACTER_MAXIMUM_LENGTH");
                }
                columnInfo.OrdinalPosition = (int)row.Field<long>("ORDINAL_POSITION");

                if (row.Field<bool>("COLUMN_HASDEFAULT"))
                {
                    columnInfo.DefaultValue = row.Field<string>("COLUMN_DEFAULT");
                }

                if (row["NUMERIC_PRECISION"] != DBNull.Value)
                {
                    columnInfo.Precision = row.Field<int>("NUMERIC_PRECISION");
                }

                if (row["NUMERIC_SCALE"] != DBNull.Value)
                {
                    columnInfo.Scale = row.Field<int>("NUMERIC_SCALE");
                }

                if (primaryKeySchema.Rows.OfType<DataRow>().Any(pkRow =>
                    pkRow.Field<string>("COLUMN_NAME").Equals(columnInfo.ColumnName, StringComparison.InvariantCultureIgnoreCase)))
                {
                    columnInfo.KeyType = KeyType.PrimaryKey;
                }

                if (columnInfo.KeyType == KeyType.None && foreignKeySchema is not null)
                {
                    if (foreignKeySchema.Rows.OfType<DataRow>().Any(fkRow =>
                        fkRow.Field<string>("FK_COLUMN_NAME").Equals(columnInfo.ColumnName, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        columnInfo.KeyType = KeyType.ForeignKey;
                    }
                }

                var otherRow = schema.Rows.OfType<DataRow>().FirstOrDefault(row =>
                    row.Field<string>("BaseTableName").Equals(tableName, StringComparison.InvariantCultureIgnoreCase) &&
                    row.Field<string>("ColumnName").Equals(columnInfo.ColumnName, StringComparison.InvariantCultureIgnoreCase));

                if (otherRow is not null)
                {
                    columnInfo.IsAutoIncremented = otherRow.Field<bool>("IsAutoIncrement");
                }

                columnData.Add(columnInfo);
            }

            return columnData;
        }

        /// <summary>
        /// Returns the column details for <paramref name="tableName"/> whose names appear in <paramref name="columnNames"/>.
        /// </summary>
        /// <param name="tableName">The table passed to <see cref="GetColumnData(OleDbConnection, string)"/>.</param>
        /// <param name="columnNames">The column names to keep. Matching uses the default string comparer, which is case-sensitive. Names that are not columns of the table are ignored.</param>
        /// <returns>
        /// A <see cref="ColumnInfoCollection"/> of the matching columns, in the same order as <see cref="GetColumnData(OleDbConnection, string)"/>. The collection is empty when nothing matches.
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
        /// Returns foreign-key details for <paramref name="tableName"/> from the OLE DB foreign-key schema rowset.
        /// </summary>
        /// <param name="tableName">The foreign-key table name. Catalog and schema restrictions are left unset.</param>
        /// <returns>
        /// A <see cref="ForeignKeyInfoCollection"/> with one entry per schema row. The collection is empty when the rowset has no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again after the rowset is read when this method opened it.
        /// Each row supplies the foreign and primary table, column, and constraint names. A null schema rowset fails the call.
        /// </remarks>
        public ForeignKeyInfoCollection GetForeignKeyData(string tableName)
        {
            object[] foreignKeyRestrictions = new object[] { null, null, null, null, null, tableName };

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using var foreignKeySchema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Foreign_Keys, foreignKeyRestrictions);

            if (!alreadyOpen)
            {
                connection.Close();
            }

            var foreignKeyData = new ForeignKeyInfoCollection();
            foreach (DataRow row in foreignKeySchema.Rows)
            {
                var fkInfo = new ForeignKeyInfo
                {
                    ForeignKeyColumn = row.Field<string>("FK_COLUMN_NAME"),
                    ForeignKeyName = row.Field<string>("FK_NAME"),
                    ForeignKeyTable = row.Field<string>("FK_TABLE_NAME"),
                    PrimaryKeyColumn = row.Field<string>("PK_COLUMN_NAME"),
                    PrimaryKeyName = row.Field<string>("PK_NAME"),
                    PrimaryKeyTable = row.Field<string>("PK_TABLE_NAME")
                };
                foreignKeyData.Add(fkInfo);
            }
            return foreignKeyData;
        }

        /// <summary>
        /// Returns the number of rows in <paramref name="tableName"/>.
        /// </summary>
        /// <param name="tableName">The table to count. The name is inserted between square brackets in <c>SELECT COUNT(*)</c>.</param>
        /// <returns>The row count of <paramref name="tableName"/>.</returns>
        /// <remarks>
        /// Reading the count opens this connection when it is closed and leaves it open.
        /// The database scalar is cast to <see cref="int"/>, so a null scalar or a scalar of another runtime type fails the call.
        /// </remarks>
        public int GetRowCount(string tableName)
        {
            using var commandBuilder = new OleDbCommandBuilder();
            return connection.ExecuteScalar($"SELECT COUNT(*) FROM [{tableName}]");
        }

        /// <summary>
        /// Returns table names visible to this connection.
        /// </summary>
        /// <param name="includeViews">
        /// <see langword="true"/> to append view names after the table names. <see langword="false"/>, the default, to return only tables.
        /// </param>
        /// <returns>
        /// Table names from the OLE DB tables schema rowset, restricted to table type <c>TABLE</c>.
        /// When <paramref name="includeViews"/> is <see langword="true"/>, view names from the views schema rowset are appended.
        /// The sequence is empty when those rowsets have no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// Catalog and schema restrictions are left unset. A null schema rowset fails the call.
        /// </remarks>
        public IEnumerable<string> GetTableNames(bool includeViews = false)
        {
            var results = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using var tableSchema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
            foreach (DataRow row in tableSchema.Rows)
            {
                results.Add(row.Field<string>("TABLE_NAME"));
            }

            if (includeViews)
            {
                using var viewSchema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Views, null);
                foreach (DataRow row in viewSchema.Rows)
                {
                    results.Add(row.Field<string>("TABLE_NAME"));
                }
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return results;
        }

        /// <summary>
        /// Returns view names visible to this connection.
        /// </summary>
        /// <returns>
        /// View names from the OLE DB views schema rowset. The sequence is empty when that rowset has no rows.
        /// </returns>
        /// <remarks>
        /// Opens this connection when it is closed, and closes it again when this method opened it and the call returns normally.
        /// A null schema rowset fails the call.
        /// </remarks>
        public IEnumerable<string> GetViewNames()
        {
            var results = new List<string>();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using var viewSchema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Views, null);
            foreach (DataRow row in viewSchema.Rows)
            {
                results.Add(row.Field<string>("TABLE_NAME"));
            }

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return results;
        }
    }
}