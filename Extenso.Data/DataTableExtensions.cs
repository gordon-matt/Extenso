using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace Extenso.Data;

/// <summary>
/// Provides extension methods for <see cref="DataTable"/> aggregation and delimited-text export.
/// </summary>
public static class DataTableExtensions
{
    extension(DataTable table)
    {
        /// <summary>
        /// Returns the average of <paramref name="columnName"/> across every row.
        /// </summary>
        /// <typeparam name="T">The type to convert the aggregate result to.</typeparam>
        /// <param name="columnName">The name of the column passed to the <c>AVG</c> expression.</param>
        /// <returns>The average, converted to <typeparamref name="T"/>.</returns>
        public T ComputeAverage<T>(string columnName) => table.Compute<T>(columnName, "AVG");

        /// <summary>
        /// Returns the number of rows counted for <paramref name="columnName"/>.
        /// </summary>
        /// <typeparam name="T">The type to convert the aggregate result to.</typeparam>
        /// <param name="columnName">The name of the column passed to the <c>COUNT</c> expression.</param>
        /// <returns>The count, converted to <typeparamref name="T"/>.</returns>
        public T ComputeCount<T>(string columnName) => table.Compute<T>(columnName, "COUNT");

        /// <summary>
        /// Returns the maximum value of <paramref name="columnName"/> across every row.
        /// </summary>
        /// <typeparam name="T">The type to convert the aggregate result to.</typeparam>
        /// <param name="columnName">The name of the column passed to the <c>MAX</c> expression.</param>
        /// <returns>The maximum, converted to <typeparamref name="T"/>.</returns>
        public T ComputeMax<T>(string columnName) => table.Compute<T>(columnName, "MAX");

        /// <summary>
        /// Returns the minimum value of <paramref name="columnName"/> across every row.
        /// </summary>
        /// <typeparam name="T">The type to convert the aggregate result to.</typeparam>
        /// <param name="columnName">The name of the column passed to the <c>MIN</c> expression.</param>
        /// <returns>The minimum, converted to <typeparamref name="T"/>.</returns>
        public T ComputeMin<T>(string columnName) => table.Compute<T>(columnName, "MIN");

        /// <summary>
        /// Returns the sum of <paramref name="columnName"/> across every row.
        /// </summary>
        /// <typeparam name="T">The type to convert the aggregate result to.</typeparam>
        /// <param name="columnName">The name of the column passed to the <c>SUM</c> expression.</param>
        /// <returns>The sum, converted to <typeparamref name="T"/>.</returns>
        public T ComputeSum<T>(string columnName) => table.Compute<T>(columnName, "SUM");

        /// <summary>
        /// Evaluates <paramref name="functionName"/>(<paramref name="columnName"/>) with <see cref="DataTable.Compute(string, string)"/> and converts the result.
        /// </summary>
        /// <typeparam name="T">The type to convert the aggregate result to.</typeparam>
        /// <param name="columnName">The column name inserted into the aggregate expression. It is not quoted.</param>
        /// <param name="functionName">The aggregate function name, such as <c>AVG</c>, <c>COUNT</c>, <c>MAX</c>, <c>MIN</c>, or <c>SUM</c>.</param>
        /// <returns>The aggregate over all rows (the filter expression is empty), converted to <typeparamref name="T"/>.</returns>
        public T Compute<T>(string columnName, string functionName) =>
            (T)Convert.ChangeType(table.Compute(string.Format("{1}({0})", columnName, functionName), string.Empty), typeof(T));

        /// <summary>
        /// Writes this table as comma-separated text.
        /// </summary>
        /// <param name="outputColumnNames"><see langword="true"/> to emit a header row of column names.</param>
        /// <param name="alwaysEnquote">
        /// <see langword="true"/> to wrap every field in double quotes.
        /// <see langword="false"/> to quote a field only when it contains a comma, and to replace line breaks and tabs in unquoted fields with spaces.
        /// </param>
        /// <returns>The CSV text, including a trailing newline after each row.</returns>
        public string ToCsv(bool outputColumnNames = true, bool alwaysEnquote = true) =>
            ToDelimited(table, ",", outputColumnNames, alwaysEnquote);

        /// <summary>
        /// Writes this table as a comma-separated file.
        /// </summary>
        /// <param name="filePath">The file to create or overwrite. Parent directories are created when they do not exist.</param>
        /// <param name="outputColumnNames"><see langword="true"/> to emit a header row of column names.</param>
        /// <param name="alwaysEnquote">
        /// <see langword="true"/> to wrap every field in double quotes.
        /// <see langword="false"/> to quote a field only when it contains a comma.
        /// </param>
        /// <returns><see langword="true"/> if the file was written; <see langword="false"/> if writing failed.</returns>
        public bool ToCsv(string filePath, bool outputColumnNames = true, bool alwaysEnquote = true) =>
            ToDelimited(table, filePath, ",", outputColumnNames, alwaysEnquote);

        /// <summary>
        /// Writes this table as delimited text.
        /// </summary>
        /// <param name="delimiter">The field separator. The default is a comma.</param>
        /// <param name="outputColumnNames"><see langword="true"/> to emit a header row of column names.</param>
        /// <param name="alwaysEnquote">
        /// <see langword="true"/> to wrap every field in double quotes. Quotes already in a value are doubled.
        /// <see langword="false"/> to quote a field only when it contains <paramref name="delimiter"/>, and to replace line breaks and tabs in unquoted fields with spaces.
        /// </param>
        /// <returns>The delimited text, including a trailing newline after each row.</returns>
        public string ToDelimited(string delimiter = ",", bool outputColumnNames = true, bool alwaysEnquote = true)
        {
            var sb = new StringBuilder(2000);

            #region Column Names

            if (outputColumnNames)
            {
                foreach (DataColumn column in table.Columns)
                {
                    if (alwaysEnquote || column.ColumnName.Contains(delimiter))
                    {
                        sb.Append(column.ColumnName.EnquoteDouble());
                    }
                    else
                    {
                        sb.Append(column.ColumnName);
                    }

                    sb.Append(delimiter);
                }
                sb.Remove(sb.Length - 1, 1);
                sb.Append(Environment.NewLine);
            }

            #endregion Column Names

            #region Rows (Data)

            foreach (DataRow row in table.Rows)
            {
                foreach (DataColumn column in table.Columns)
                {
                    string value = row[column].ToString().Replace("\"", "\"\"");

                    if (alwaysEnquote || value.Contains(delimiter))
                    {
                        sb.Append(value.EnquoteDouble());
                    }
                    else
                    {
                        value = Regex.Replace(value, @"\r\n", " ");
                        value = Regex.Replace(value, @"\t|\r|\n", " ");
                        sb.Append(value);
                    }

                    sb.Append(delimiter);
                }

                //Remove Last ','
                sb.Remove(sb.Length - 1, 1);
                sb.Append(Environment.NewLine);
            }

            #endregion Rows (Data)

            return sb.ToString();
        }

        /// <summary>
        /// Writes this table to a file as delimited text.
        /// </summary>
        /// <param name="filePath">The file to create or overwrite. Parent directories are created when they do not exist.</param>
        /// <param name="delimiter">The field separator. The default is a comma.</param>
        /// <param name="outputColumnNames"><see langword="true"/> to emit a header row of column names.</param>
        /// <param name="alwaysEnquote">
        /// <see langword="true"/> to wrap every field in double quotes.
        /// <see langword="false"/> to quote a field only when it contains <paramref name="delimiter"/>.
        /// </param>
        /// <returns><see langword="true"/> if the file was written; <see langword="false"/> if writing failed.</returns>
        public bool ToDelimited(string filePath, string delimiter = ",", bool outputColumnNames = true, bool alwaysEnquote = true) =>
            table.ToDelimited(delimiter, outputColumnNames, alwaysEnquote).ToFile(filePath);
    }
}