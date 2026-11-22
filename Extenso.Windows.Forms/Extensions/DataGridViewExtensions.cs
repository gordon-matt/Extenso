namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods for <see cref="DataGridView"/> and <see cref="DataGridViewColumn"/>.
/// </summary>
public static class DataGridViewExtensions
{
    extension(DataGridView dataGridView)
    {
        /// <summary>
        /// Sizes each column to its cells, or caps the width when the longest value exceeds a character limit.
        /// </summary>
        /// <param name="columnLengthLimit">The maximum character length that still uses <see cref="DataGridViewAutoSizeColumnMode.AllCells"/>.</param>
        /// <param name="maxColumnWidth">The width, in pixels, assigned to a column whose longest value is longer than <paramref name="columnLengthLimit"/>.</param>
        /// <remarks>
        /// A column at or under the limit gets <see cref="DataGridViewAutoSizeColumnMode.AllCells"/>.
        /// A longer column gets <see cref="DataGridViewColumn.Width"/> set to <paramref name="maxColumnWidth"/> and keeps its current <see cref="DataGridViewColumn.AutoSizeMode"/>.
        /// </remarks>
        public void AutoSizeColumnsWithTrim(int columnLengthLimit, int maxColumnWidth)
        {
            int columnLength;
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                columnLength = column.ColumnLength();

                if (columnLength > columnLengthLimit)
                {
                    column.Width = maxColumnWidth;
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
        }
    }

    extension(DataGridViewColumn column)
    {
        /// <summary>
        /// Finds the longest cell value in the column, measured in characters.
        /// </summary>
        /// <returns>The largest <see cref="object.ToString"/> length among the column's cell values. The result is 0 when the grid has no rows.</returns>
        /// <remarks>
        /// The column must belong to a <see cref="DataGridView"/>.
        /// Each cell's <see cref="DataGridViewCell.Value"/> is converted with <see cref="object.ToString"/>, so a <see langword="null"/> value cannot be measured.
        /// The column header is not included.
        /// </remarks>
        public int ColumnLength()
        {
            int length = 0;
            int i;
            foreach (DataGridViewRow row in column.DataGridView.Rows)
            {
                i = row.Cells[column.Name].Value.ToString().Length;
                if (i > length)
                {
                    length = i;
                }
            }
            return length;
        }
    }
}
