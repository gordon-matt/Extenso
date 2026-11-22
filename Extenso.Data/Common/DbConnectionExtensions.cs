using System.Data;
using System.Data.Common;
using System.Reflection;
using Extenso.Collections;
using Humanizer;
using Microsoft.Data.SqlClient;

namespace Extenso.Data.Common;

/// <summary>
/// Provides extension methods for executing commands, inserting rows, and validating a <see cref="DbConnection"/>.
/// </summary>
public static class DbConnectionExtensions
{
    extension(DbConnection connection)
    {
        /// <summary>
        /// Creates a <see cref="DbParameter"/> from this connection's provider factory and sets its name and value.
        /// </summary>
        /// <param name="parameterName">The name to set for the parameter.</param>
        /// <param name="value">The value to set for the parameter. A <see langword="null"/> value is left as <see langword="null"/>.</param>
        /// <returns>A new <see cref="DbParameter"/> that has not been added to a command.</returns>
        public DbParameter CreateParameter(string parameterName, object value)
        {
            var param = GetDbProviderFactory(connection).CreateParameter();
            param.ParameterName = parameterName;
            param.Value = value;
            return param;
        }

        /// <summary>
        /// Executes <paramref name="queryText"/> and returns the first column of the first row as an <see cref="int"/>.
        /// </summary>
        /// <param name="queryText">The command text to execute. It is not specific to one database provider.</param>
        /// <param name="parameters">Parameters added to the command. A <see langword="null"/> value is replaced with <see cref="DBNull.Value"/>.</param>
        /// <returns>The first column of the first row, converted to <see cref="int"/>. Other columns and rows are ignored.</returns>
        /// <remarks>
        /// Opens the connection when it is closed and leaves it open. The command timeout is 300 seconds.
        /// </remarks>
        public int ExecuteScalar(string queryText, params DbParameter[] parameters)
        {
            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            return connection.ExecuteScalar<int>(queryText, parameters);
        }

        /// <summary>
        /// Executes <paramref name="queryText"/> and returns the first column of the first row as <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the scalar value. The database value is cast directly to <typeparamref name="T"/>.</typeparam>
        /// <param name="queryText">The command text to execute. It is not specific to one database provider.</param>
        /// <param name="parameters">Parameters added to the command. A <see langword="null"/> value is replaced with <see cref="DBNull.Value"/>.</param>
        /// <returns>The first column of the first row. Other columns and rows are ignored.</returns>
        /// <remarks>
        /// Opens the connection when it is closed and leaves it open. The command timeout is 300 seconds.
        /// A database null does not become <see langword="null"/>; the cast of <see cref="DBNull"/> fails.
        /// </remarks>
        public T ExecuteScalar<T>(string queryText, params DbParameter[] parameters)
        {
            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using var command = connection.CreateCommand();
            command.CommandTimeout = 300;
            command.CommandType = CommandType.Text;
            command.CommandText = queryText;

            if (!parameters.IsNullOrEmpty())
            {
                command.Parameters.AddRange(parameters);
                command.Parameters.EnsureDbNulls();
            }

            return (T)command.ExecuteScalar();
        }

        /// <summary>
        /// Executes <paramref name="queryText"/> and returns the number of rows affected.
        /// </summary>
        /// <param name="queryText">The command text to execute. It is not specific to one database provider.</param>
        /// <param name="parameters">Parameters added to the command. A <see langword="null"/> value is replaced with <see cref="DBNull.Value"/>.</param>
        /// <returns>The number of rows affected.</returns>
        /// <remarks>Opens the connection when it is closed and leaves it open. The command timeout is 300 seconds.</remarks>
        public int ExecuteNonQuery(string queryText, params DbParameter[] parameters)
        {
            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            using var command = connection.CreateCommand();
            command.CommandTimeout = 300;
            command.CommandType = CommandType.Text;
            command.CommandText = queryText;

            if (!parameters.IsNullOrEmpty())
            {
                command.Parameters.AddRange(parameters);
                command.Parameters.EnsureDbNulls();
            }

            return command.ExecuteNonQuery();
        }

        /// <summary>
        /// Gets the provider factory associated with this connection.
        /// </summary>
        /// <returns>
        /// <see cref="SqlClientFactory.Instance"/> when this connection is a <see cref="SqlConnection"/>;
        /// otherwise the factory registered for the connection's provider invariant name.
        /// </returns>
        public DbProviderFactory GetDbProviderFactory() => connection is SqlConnection ? SqlClientFactory.Instance : DbProviderFactories.GetFactory(connection);// Only use reflection as last option//return (DbProviderFactory)connection.GetPrivatePropertyValue("DbProviderFactory");

        /// <summary>
        /// Executes <paramref name="storedProcedure"/> and fills a <see cref="DataSet"/> with every result set.
        /// </summary>
        /// <param name="storedProcedure">The stored procedure name assigned to <see cref="DbCommand.CommandText"/>.</param>
        /// <param name="parameters">Parameters added to the command. A <see langword="null"/> value is replaced with <see cref="DBNull.Value"/>.</param>
        /// <returns>The filled <see cref="DataSet"/>. Output parameter values are discarded; use the overload that returns them.</returns>
        public DataSet ExecuteStoredProcedure(string storedProcedure, IEnumerable<DbParameter> parameters) => connection.ExecuteStoredProcedure(storedProcedure, parameters, out _);

        /// <summary>
        /// Executes <paramref name="storedProcedure"/> and fills a <see cref="DataSet"/> with every result set.
        /// </summary>
        /// <param name="storedProcedure">The stored procedure name assigned to <see cref="DbCommand.CommandText"/>.</param>
        /// <param name="parameters">Parameters added to the command. A <see langword="null"/> value is replaced with <see cref="DBNull.Value"/>.</param>
        /// <param name="outputValues">
        /// Receives the output parameters, keyed by <see cref="DbParameter.ParameterName"/>.
        /// Only parameters whose <see cref="ParameterDirection"/> is <see cref="ParameterDirection.Output"/> are included.
        /// </param>
        /// <returns>The filled <see cref="DataSet"/>.</returns>
        /// <remarks>The connection is not opened or closed by this method. <see cref="DbDataAdapter.Fill(DataSet)"/> opens it when required.</remarks>
        public DataSet ExecuteStoredProcedure(
            string storedProcedure, IEnumerable<DbParameter> parameters, out Dictionary<string, object> outputValues)
        {
            using var command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = storedProcedure;
            parameters.ForEach(p => command.Parameters.Add(p));
            command.Parameters.EnsureDbNulls();
            var dataSet = new DataSet();

            var factory = connection.GetDbProviderFactory();
            using (var adapter = factory.CreateDataAdapter())
            {
                adapter.SelectCommand = command;
                adapter.Fill(dataSet);
            }

            outputValues = [];

            foreach (DbParameter param in command.Parameters)
            {
                if (param.Direction == ParameterDirection.Output)
                {
                    outputValues.Add(param.ParameterName, param.Value);
                }
            }

            return dataSet;
        }

        /// <summary>
        /// Executes <paramref name="storedProcedure"/> and returns the number of rows affected.
        /// </summary>
        /// <param name="storedProcedure">The stored procedure name assigned to <see cref="DbCommand.CommandText"/>.</param>
        /// <param name="parameters">Parameters added to the command. A <see langword="null"/> value is replaced with <see cref="DBNull.Value"/>.</param>
        /// <returns>The number of rows affected. Output parameter values are not returned.</returns>
        /// <remarks>Opens the connection when it is closed, and closes it again only if this method opened it.</remarks>
        public int ExecuteNonQueryStoredProcedure(string storedProcedure, IEnumerable<DbParameter> parameters)
        {
            using var command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = storedProcedure;
            parameters.ForEach(p => command.Parameters.Add(p));
            command.Parameters.EnsureDbNulls();

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            int rowsAffected = command.ExecuteNonQuery();

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return rowsAffected;
        }

        /// <summary>
        /// Inserts <paramref name="entity"/> into <paramref name="tableName"/> using one parameterized <c>INSERT</c>.
        /// </summary>
        /// <typeparam name="T">The type of entity to insert. Public instance properties supply the column values.</typeparam>
        /// <param name="entity">The entity to insert.</param>
        /// <param name="tableName">The destination table name. It is quoted by the provider's <see cref="DbCommandBuilder"/>.</param>
        /// <param name="schema">The destination schema. When <see langword="null"/> or empty, only <paramref name="tableName"/> is quoted.</param>
        /// <param name="mappings">
        /// Maps a property name to a column name. When <see langword="null"/> or empty, every public property is mapped to a column of the same name.
        /// </param>
        /// <returns>The number of rows affected.</returns>
        /// <remarks>
        /// <para>Opens the connection when it is closed, and closes it again only if this method opened it.</para>
        /// <para>
        /// <see cref="bool"/> values are sent as <c>1</c> or <c>0</c>. Apostrophes in <see cref="string"/> values are doubled before they are assigned to the parameter.
        /// A <see langword="null"/> property value is assigned as <see langword="null"/> and is not converted to <see cref="DBNull.Value"/>.
        /// </para>
        /// </remarks>
        public int Insert<T>(T entity, string tableName, string schema = null, IDictionary<string, string> mappings = null)
        {
            if (mappings.IsNullOrEmpty())
            {
                mappings = typeof(T).GetTypeInfo().GetProperties()
                    .ToDictionary(k => k.Name, v => v.Name);
            }

            const string INSERT_INTO_FORMAT = "INSERT INTO {0}({1}) VALUES({2})";
            var parameterNames = CreateParameterNames(mappings.Values);

            using var commandBuilder = connection.GetDbProviderFactory().CreateCommandBuilder();
            string fieldNames = parameterNames.Keys.Select(commandBuilder.QuoteIdentifier).Join(",");
            var properties = typeof(T).GetTypeInfo().GetProperties();

            using var command = connection.CreateCommand();
            string commandText = string.Format(INSERT_INTO_FORMAT, GetFullTableName(connection, tableName, schema), fieldNames, parameterNames.Values.Join(","));
            command.CommandType = CommandType.Text;
            command.CommandText = commandText;

            mappings.ForEach(mapping =>
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = parameterNames[mapping.Value];
                var property = properties.Single(p => p.Name == mapping.Key);
                parameter.DbType = DataTypeConvertor.GetDbType(property.PropertyType);
                parameter.Value = GetFormattedValue(property.PropertyType, property.GetValue(entity, null));
                command.Parameters.Add(parameter);
            });

            bool alreadyOpen = connection.State != ConnectionState.Closed;

            if (!alreadyOpen)
            {
                connection.Open();
            }

            int rowsAffected = command.ExecuteNonQuery();

            if (!alreadyOpen)
            {
                connection.Close();
            }

            return rowsAffected;
        }

        /// <summary>
        /// Inserts each item in <paramref name="entities"/> into <paramref name="tableName"/> inside one transaction.
        /// </summary>
        /// <typeparam name="T">The type of entity to insert. Public instance properties supply the column values.</typeparam>
        /// <param name="entities">The entities to insert. The same command is executed once per entity.</param>
        /// <param name="tableName">The destination table name. It is quoted by the provider's <see cref="DbCommandBuilder"/>.</param>
        /// <param name="schema">The destination schema. When <see langword="null"/> or empty, only <paramref name="tableName"/> is quoted.</param>
        /// <param name="mappings">
        /// Maps a property name to a column name. When <see langword="null"/> or empty, every public property is mapped to a column of the same name.
        /// </param>
        /// <returns>The total number of rows affected.</returns>
        /// <remarks>
        /// <para>The transaction is committed after every entity is inserted. Any exception rolls the transaction back and is rethrown.</para>
        /// <para>Opens the connection when it is closed, and closes it again only if this method opened it.</para>
        /// <para>
        /// <see cref="bool"/> values are sent as <c>1</c> or <c>0</c>. Apostrophes in <see cref="string"/> values are doubled.
        /// A <see langword="null"/> property value is assigned as <see langword="null"/> and is not converted to <see cref="DBNull.Value"/>.
        /// </para>
        /// </remarks>
        public int InsertCollection<T>(IEnumerable<T> entities, string tableName, string schema = null, IDictionary<string, string> mappings = null)
        {
            if (mappings.IsNullOrEmpty())
            {
                mappings = typeof(T).GetTypeInfo().GetProperties()
                    .ToDictionary(k => k.Name, v => v.Name);
            }

            const string INSERT_INTO_FORMAT = "INSERT INTO {0}({1}) VALUES({2})";
            var parameterNames = CreateParameterNames(mappings.Values);

            using var commandBuilder = connection.GetDbProviderFactory().CreateCommandBuilder();
            string fieldNames = parameterNames.Keys.Select(commandBuilder.QuoteIdentifier).Join(",");
            var properties = typeof(T).GetTypeInfo().GetProperties();

            using var command = connection.CreateCommand();
            string commandText = string.Format(INSERT_INTO_FORMAT, GetFullTableName(connection, tableName, schema), fieldNames, parameterNames.Values.Join(","));
            command.CommandType = CommandType.Text;
            command.CommandText = commandText;

            mappings.ForEach(mapping =>
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = parameterNames[mapping.Value];
                var property = properties.Single(p => p.Name == mapping.Key);
                parameter.DbType = DataTypeConvertor.GetDbType(property.PropertyType);
                command.Parameters.Add(parameter);
            });

            bool alreadyOpen = connection.State != ConnectionState.Closed;
            if (!alreadyOpen)
            {
                connection.Open();
            }

            int rowsAffected = 0;
            using var transaction = connection.BeginTransaction();
            command.Transaction = transaction;

            try
            {
                foreach (var entity in entities)
                {
                    properties.ForEach(property =>
                    {
                        if (mappings.ContainsKey(property.Name))
                        {
                            command.Parameters[parameterNames[mappings[property.Name]]].Value =
                                GetFormattedValue(property.PropertyType, property.GetValue(entity, null));
                        }
                    });
                    rowsAffected += command.ExecuteNonQuery();
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            finally
            {
                if (!alreadyOpen)
                {
                    connection.Close();
                }
            }

            return rowsAffected;
        }

        /// <summary>
        /// Inserts each row of <paramref name="table"/> into <paramref name="tableName"/> inside one transaction.
        /// </summary>
        /// <param name="table">The rows to insert. Column values are sent as they are stored; they are not reformatted.</param>
        /// <param name="tableName">The destination table name. It is quoted by the provider's <see cref="DbCommandBuilder"/>.</param>
        /// <param name="schema">The destination schema. When <see langword="null"/> or empty, only <paramref name="tableName"/> is quoted.</param>
        /// <param name="mappings">
        /// Maps a <see cref="DataColumn.ColumnName"/> in <paramref name="table"/> to a destination column name.
        /// When <see langword="null"/> or empty, every column is mapped to a destination column of the same name.
        /// </param>
        /// <returns>The total number of rows affected.</returns>
        /// <remarks>
        /// The transaction is committed after every row is inserted. Any exception rolls the transaction back and is rethrown.
        /// Opens the connection when it is closed, and closes it again only if this method opened it.
        /// </remarks>
        public int InsertDataTable(DataTable table, string tableName, string schema = null, IDictionary<string, string> mappings = null)
        {
            if (mappings.IsNullOrEmpty())
            {
                mappings = table.Columns.OfType<DataColumn>()
                    .ToDictionary(k => k.ColumnName, v => v.ColumnName);
            }

            const string INSERT_INTO_FORMAT = "INSERT INTO {0}({1}) VALUES({2})";
            var parameterNames = CreateParameterNames(mappings.Values);

            using var commandBuilder = connection.GetDbProviderFactory().CreateCommandBuilder();
            string fieldNames = parameterNames.Keys.Select(commandBuilder.QuoteIdentifier).Join(",");

            var columns = table.Columns.OfType<DataColumn>().Select(x => new { x.ColumnName, x.DataType });

            using var command = connection.CreateCommand();
            string commandText = string.Format(INSERT_INTO_FORMAT, GetFullTableName(connection, tableName, schema), fieldNames, parameterNames.Values.Join(","));
            command.CommandType = CommandType.Text;
            command.CommandText = commandText;

            mappings.ForEach(mapping =>
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = parameterNames[mapping.Value];
                var column = columns.Single(x => x.ColumnName == mapping.Key);
                parameter.DbType = DataTypeConvertor.GetDbType(column.DataType);
                command.Parameters.Add(parameter);
            });

            bool alreadyOpen = connection.State != ConnectionState.Closed;
            if (!alreadyOpen)
            {
                connection.Open();
            }

            int rowsAffected = 0;
            using var transaction = connection.BeginTransaction();
            command.Transaction = transaction;

            try
            {
                foreach (DataRow row in table.Rows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        if (mappings.ContainsKey(column.ColumnName))
                        {
                            command.Parameters[parameterNames[mappings[column.ColumnName]]].Value = row[column];
                        }
                    }
                    rowsAffected += command.ExecuteNonQuery();
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            finally
            {
                if (!alreadyOpen)
                {
                    connection.Close();
                }
            }

            return rowsAffected;
        }

        /// <summary>
        /// Tries to open this connection, waiting through up to five connecting attempts.
        /// </summary>
        /// <returns><see langword="true"/> when the connection state is <see cref="ConnectionState.Open"/>; otherwise, <see langword="false"/>.</returns>
        public bool Validate() => connection.Validate(5);

        /// <summary>
        /// Tries to open this connection.
        /// </summary>
        /// <param name="maxTries">
        /// How many times to wait 100 milliseconds while the state is <see cref="ConnectionState.Connecting"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when the state is <see cref="ConnectionState.Open"/> after waiting;
        /// <see langword="false"/> when it is not, or when opening throws <see cref="InvalidOperationException"/> or <see cref="DbException"/>.
        /// </returns>
        /// <remarks>Closes the connection again only if this method opened it.</remarks>
        public bool Validate(byte maxTries)
        {
            try
            {
                bool alreadyOpen = connection.State != ConnectionState.Closed;

                if (!alreadyOpen)
                {
                    connection.Open();
                }

                byte numberOfTries = 1;
                while (connection.State == ConnectionState.Connecting && numberOfTries <= maxTries)
                {
                    Thread.Sleep(100);
                    numberOfTries++;
                }
                bool valid = connection.State == ConnectionState.Open;

                if (!alreadyOpen)
                {
                    connection.Close();
                }

                return valid;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            catch (DbException)
            {
                return false;
            }
        }
    }

    private static object GetFormattedValue(Type type, object value) => value == null
        ? null
        : type.Name switch
        {
            "Boolean" => (bool)value ? 1 : 0,
            "String" => ((string)value).Replace("'", "''"),
            "DBNull" => null,
            _ => value,
        };

    private static IDictionary<string, string> CreateParameterNames(IEnumerable<string> fieldNames)
    {
        var parameterNames = new Dictionary<string, string>();
        fieldNames.ForEach(f =>
        {
            string parameterName = f;
            "¬`!\"£$%^&*()-=+{}[]:;@'~#|<>,.?/ ".ToCharArray().ForEach(c => parameterName = parameterName.Replace(c, '_'));
            parameterNames.Add(f, parameterName.Pascalize().Prepend("@"));
        });
        return parameterNames;
    }

    private static string GetFullTableName(DbConnection connection, string tableName, string schema)
    {
        using var commandBuilder = connection.GetDbProviderFactory().CreateCommandBuilder();

        return !string.IsNullOrEmpty(schema)
            ? $"{commandBuilder.QuoteIdentifier(schema)}.{commandBuilder.QuoteIdentifier(tableName)}"
            : commandBuilder.QuoteIdentifier(tableName);
    }
}