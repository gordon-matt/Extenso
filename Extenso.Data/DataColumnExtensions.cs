using System.Data;
using Extenso.Reflection;

namespace Extenso.Data;

/// <summary>
/// Provides extension methods for changing a <see cref="DataColumn"/>'s type and measuring its values.
/// </summary>
public static class DataColumnExtensions
{
    extension(DataColumn column)
    {
        /// <summary>
        /// Replaces this column with a column of type <typeparamref name="T"/>, converting every existing value.
        /// </summary>
        /// <typeparam name="T">The <see cref="DataColumn.DataType"/> of the replacement column.</typeparam>
        /// <returns>
        /// <see langword="true"/> if every value was converted and the original column was removed;
        /// <see langword="false"/> if any value could not be parsed. On failure the table is left unchanged.
        /// </returns>
        /// <remarks>
        /// <para>
        /// Conversion is all or nothing. When <typeparamref name="T"/> is <see cref="string"/>, each value is
        /// converted with <see cref="object.ToString"/>. Enum values are converted to their names.
        /// Other target types are parsed with <c>TryParseOrDefault</c>.
        /// </para>
        /// <para>
        /// The replacement keeps the original column name. Its ordinal is not preserved; use the overload that accepts a
        /// <see cref="Func{T, TResult}"/> converter when the position must stay the same.
        /// An empty table still replaces the column and returns <see langword="true"/>.
        /// </para>
        /// </remarks>
        public bool ChangeDataType<T>()
        {
            string temp = "_1_TEMP_1_";

            var newColumn = new DataColumn(column.ColumnName + temp, typeof(T));
            column.Table.Columns.Add(newColumn);

            if (column.Table.Rows.Count > 0)
            {
                if (typeof(T) == typeof(string))
                {
                    bool isEnum = column.DataType.IsEnum;

                    foreach (DataRow row in column.Table.Rows)
                    {
                        row[newColumn] = isEnum ? Enum.ToObject(column.DataType, Convert.ToInt32(row[column])).ToString() : row[column].ToString();
                    }

                    //Delete original column
                    column.Table.Columns.Remove(column);
                    newColumn.ColumnName = newColumn.ColumnName.Replace(temp, string.Empty);
                }
                else
                {
                    bool success = column.Table.Rows[0][column].ToString().TryParseOrDefault(out T test);

                    if (success)
                    {
                        foreach (DataRow row in column.Table.Rows)
                        {
                            if (row[column].ToString().TryParseOrDefault(out T value))
                            {
                                row[newColumn] = value;
                            }
                            else
                            {
                                //Delete new column, because cannot convert all values
                                //Must convert all - not only some.
                                column.Table.Columns.Remove(newColumn);
                                return false;
                            }
                        }

                        //Delete original column
                        column.Table.Columns.Remove(column);
                        newColumn.ColumnName = newColumn.ColumnName.Replace(temp, string.Empty);
                    }
                    else
                    {
                        //Delete new column, because cannot convert
                        column.Table.Columns.Remove(newColumn);
                        return false;
                    }
                }
            }
            else
            {
                //Delete original column (now rows to convert...)
                column.Table.Columns.Remove(column);
                newColumn.ColumnName = newColumn.ColumnName.Replace(temp, string.Empty);
            }

            return true;
        }

        /// <summary>
        /// Replaces this column with a column of type <typeparamref name="TTo"/>, converting each value with <paramref name="convert"/>.
        /// </summary>
        /// <typeparam name="TFrom">The type of the values currently stored in the column.</typeparam>
        /// <typeparam name="TTo">The <see cref="DataColumn.DataType"/> of the replacement column.</typeparam>
        /// <param name="convert">Converts one cell value from <typeparamref name="TFrom"/> to <typeparamref name="TTo"/>.</param>
        /// <remarks>
        /// The replacement keeps the original column name and ordinal. Exceptions thrown by <paramref name="convert"/> are not caught.
        /// </remarks>
        public void ChangeDataType<TFrom, TTo>(Func<TFrom, TTo> convert)
        {
            string temp = "_1_TEMP_1_";

            var newColumn = new DataColumn(column.ColumnName + temp, typeof(TTo));
            column.Table.Columns.Add(newColumn);

            foreach (DataRow row in column.Table.Rows)
            {
                var value = row.Field<TFrom>(column);
                row[newColumn] = convert(value);
            }

            //Delete original column
            int ordinal = column.Ordinal;
            column.Table.Columns.Remove(column);
            newColumn.ColumnName = newColumn.ColumnName.Replace(temp, string.Empty);
            newColumn.SetOrdinal(ordinal);
        }

        /// <summary>
        /// Gets the length of the longest string stored in this column.
        /// </summary>
        /// <returns>
        /// The maximum of <see cref="string.Length"/> over each cell's <see cref="object.ToString"/> result, or <c>0</c> when the table has no rows.
        /// </returns>
        public int ColumnLength()
        {
            int length = 0;
            int i = 0;
            foreach (DataRow row in column.Table.Rows)
            {
                i = row[column.ColumnName].ToString().Length;
                if (i > length)
                {
                    length = i;
                }
            }
            return length;
        }
    }
}