using System.Data;

namespace Extenso.Data;

/// <summary>
/// Provides extension methods for exporting every table in a <see cref="DataSet"/> as delimited text.
/// </summary>
public static class DataSetExtensions
{
    extension(DataSet dataSet)
    {
        /// <summary>
        /// Writes each table as delimited text.
        /// </summary>
        /// <param name="delimiter">The field separator passed to <see cref="DataTableExtensions"/>.</param>
        /// <param name="outputColumnNames"><see langword="true"/> to emit a header row for each table.</param>
        /// <param name="alwaysEnquote"><see langword="true"/> to wrap every field in double quotes.</param>
        /// <returns>
        /// A dictionary keyed by table index. Each value is that table's delimited text.
        /// </returns>
        public IDictionary<int, string> ToDelimited(string delimiter = ",", bool outputColumnNames = true, bool alwaysEnquote = true)
        {
            var results = new Dictionary<int, string>();

            for (int i = 0; i < dataSet.Tables.Count; i++)
            {
                var table = dataSet.Tables[i];
                string csv = table.ToDelimited(
                    delimiter,
                    outputColumnNames: outputColumnNames,
                    alwaysEnquote: alwaysEnquote);
                results.Add(i, csv);
            }

            return results;
        }

        /// <summary>
        /// Writes each table to its own <c>.csv</c> file in <paramref name="directoryPath"/>.
        /// </summary>
        /// <param name="directoryPath">The directory that receives the files. It is not created by this method.</param>
        /// <param name="delimiter">The field separator. The file extension is <c>.csv</c> even when this is not a comma.</param>
        /// <param name="outputColumnNames"><see langword="true"/> to emit a header row for each table.</param>
        /// <param name="alwaysEnquote"><see langword="true"/> to wrap every field in double quotes.</param>
        /// <remarks>
        /// A table is written to <c>{TableName}.csv</c>. Tables with no name are written to <c>Table_0.csv</c>, <c>Table_1.csv</c>, and so on.
        /// </remarks>
        public void ToDelimited(string directoryPath, string delimiter = ",", bool outputColumnNames = true, bool alwaysEnquote = true)
        {
            string tableName;
            int tableCount = 0;

            foreach (DataTable table in dataSet.Tables)
            {
                tableName = !string.IsNullOrEmpty(table.TableName) ? table.TableName : $"Table_{tableCount++}";

                string filePath = Path.Combine(directoryPath, $"{tableName}.csv");
                table.ToDelimited(
                    filePath,
                    delimiter,
                    outputColumnNames: outputColumnNames,
                    alwaysEnquote: alwaysEnquote);
            }
        }
    }
}