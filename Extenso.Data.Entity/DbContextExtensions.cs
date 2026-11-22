using System.Data;
using System.Data.Common;
using Extenso.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// Provides methods that run SQL and stored procedures on the connection owned by a <see cref="DbContext"/>.
/// </summary>
public static class DbContextExtensions
{
    extension(DbContext context)
    {
        /// <summary>
        /// Executes <paramref name="queryText"/> and returns the first column of the first row.
        /// </summary>
        /// <typeparam name="T">The type of that column value.</typeparam>
        /// <param name="queryText">The SQL text to execute.</param>
        /// <returns>The first column of the first row, cast to <typeparamref name="T"/>.</returns>
        /// <remarks>
        /// Opens the context connection when it is closed, and closes it again when this method opened it. The connection is not disposed.
        /// The command timeout is 300 seconds.
        /// </remarks>
        public T ExecuteScalar<T>(string queryText)
        {
#pragma warning disable DF0010 // A DbConnection provided by the DbContext should NOT be disposed
            var connection = context.Database.GetDbConnection();
#pragma warning restore DF0010

            bool isOpen = connection.State == ConnectionState.Open;

            if (!isOpen)
            {
                connection.Open();
            }

            var result = connection.ExecuteScalar<T>(queryText);

            if (!isOpen)
            {
                connection.Close();
            }

            return result;
        }

        /// <summary>
        /// Executes <paramref name="storedProcedure"/> and returns its result sets.
        /// </summary>
        /// <param name="storedProcedure">The name of the stored procedure.</param>
        /// <param name="parameters">The parameters to pass. A <see langword="null"/> parameter value is sent as <see cref="DBNull.Value"/>.</param>
        /// <returns>The result sets filled from the stored procedure.</returns>
        /// <remarks>Opens the context connection when it is closed, and closes it again when this method opened it. The connection is not disposed.</remarks>
        public DataSet ExecuteStoredProcedure(string storedProcedure, IEnumerable<DbParameter> parameters)
        {
#pragma warning disable DF0010 // A DbConnection provided by the DbContext should NOT be disposed
            var connection = context.Database.GetDbConnection();
#pragma warning restore DF0010

            bool isOpen = connection.State == ConnectionState.Open;

            if (!isOpen)
            {
                connection.Open();
            }

            var result = connection.ExecuteStoredProcedure(storedProcedure, parameters);

            if (!isOpen)
            {
                connection.Close();
            }

            return result;
        }

        /// <summary>
        /// Executes <paramref name="storedProcedure"/> and returns its result sets and output parameter values.
        /// </summary>
        /// <param name="storedProcedure">The name of the stored procedure.</param>
        /// <param name="parameters">The parameters to pass, including any output parameters. A <see langword="null"/> parameter value is sent as <see cref="DBNull.Value"/>.</param>
        /// <param name="outputValues">When this method returns, contains the names and values of parameters whose direction is <see cref="ParameterDirection.Output"/>.</param>
        /// <returns>The result sets filled from the stored procedure.</returns>
        /// <remarks>
        /// Opens the context connection when it is closed, and closes it again when this method opened it. The connection is not disposed.
        /// Parameters whose direction is <see cref="ParameterDirection.InputOutput"/> are not copied to <paramref name="outputValues"/>.
        /// </remarks>
        public DataSet ExecuteStoredProcedure(string storedProcedure, IEnumerable<DbParameter> parameters, out Dictionary<string, object> outputValues)
        {
#pragma warning disable DF0010 // A DbConnection provided by the DbContext should NOT be disposed
            var connection = context.Database.GetDbConnection();
#pragma warning restore DF0010

            bool isOpen = connection.State == ConnectionState.Open;

            if (!isOpen)
            {
                connection.Open();
            }

            var result = connection.ExecuteStoredProcedure(storedProcedure, parameters, out outputValues);

            if (!isOpen)
            {
                connection.Close();
            }

            return result;
        }

        /// <summary>
        /// Executes <paramref name="storedProcedure"/> and returns the number of rows affected.
        /// </summary>
        /// <param name="storedProcedure">The name of the stored procedure.</param>
        /// <param name="parameters">The parameters to pass. A <see langword="null"/> parameter value is sent as <see cref="DBNull.Value"/>.</param>
        /// <returns>The number of rows affected.</returns>
        /// <remarks>Opens the context connection when it is closed, and closes it again when this method opened it. The connection is not disposed.</remarks>
        public int ExecuteNonQueryStoredProcedure(string storedProcedure, IEnumerable<DbParameter> parameters)
        {
#pragma warning disable DF0010 // A DbConnection provided by the DbContext should NOT be disposed
            var connection = context.Database.GetDbConnection();
#pragma warning restore DF0010

            bool isOpen = connection.State == ConnectionState.Open;

            if (!isOpen)
            {
                connection.Open();
            }

            int result = connection.ExecuteNonQueryStoredProcedure(storedProcedure, parameters);

            if (!isOpen)
            {
                connection.Close();
            }

            return result;
        }

        /// <summary>
        /// Creates a parameter on the context connection.
        /// </summary>
        /// <param name="parameterName">The parameter name.</param>
        /// <param name="value">The parameter value.</param>
        /// <returns>A provider parameter with <paramref name="parameterName"/> and <paramref name="value"/>.</returns>
        public DbParameter CreateParameter(string parameterName, object value)
        {
#pragma warning disable DF0010 // A DbConnection provided by the DbContext should NOT be disposed
            var connection = context.Database.GetDbConnection();
#pragma warning restore DF0010

            return connection.CreateParameter(parameterName, value);
        }
    }
}
