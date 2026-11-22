using System.Data;

namespace Extenso.Data;

/// <summary>
/// Provides extension methods for adding several columns to a <see cref="DataColumnCollection"/> in one call.
/// </summary>
public static class DataColumnCollectionExtensions
{
    extension(DataColumnCollection dataColumns)
    {
        /// <summary>
        /// Adds a string column for each name in <paramref name="columnNames"/>.
        /// </summary>
        /// <param name="columnNames">The names of the columns to add. Each becomes a <see cref="string"/> column.</param>
        public void AddRange(params ReadOnlySpan<string> columnNames)
        {
            foreach (string columnName in columnNames)
            {
                dataColumns.Add(columnName);
            }
        }

        /// <summary>
        /// Adds each column in <paramref name="columns"/> to this collection.
        /// </summary>
        /// <param name="columns">The columns to add. A column that already belongs to another table cannot be added.</param>
        public void AddRange(params ReadOnlySpan<DataColumn> columns)
        {
            foreach (var column in columns)
            {
                dataColumns.Add(column);
            }
        }
    }
}