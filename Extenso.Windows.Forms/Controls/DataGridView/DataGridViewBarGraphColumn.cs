namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Hosts read-only cells that paint their values as bars scaled against <see cref="MaxValue"/>.
/// </summary>
public class DataGridViewBarGraphColumn : DataGridViewColumn
{
    /// <summary>
    /// Holds the maximum value used to scale the bars. <see cref="CalcMaxValue"/> writes this field.
    /// </summary>
    public long MaxValue;

    private bool needsRecalc = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewBarGraphColumn"/> class that is read-only and uses a <see cref="DataGridViewBarGraphCell"/> template.
    /// </summary>
    public DataGridViewBarGraphColumn()
    {
        this.CellTemplate = new DataGridViewBarGraphCell();
        this.ReadOnly = true;
    }

    /// <summary>
    /// Scans the grid once and stores the largest convertible cell value in <see cref="MaxValue"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The scan reads <c>Rows[row].Cells[DisplayIndex]</c>, so the column's display position is used as the cell index.
    /// A value that cannot be converted sets <see cref="MaxValue"/> to 1 and the scan continues.
    /// </para>
    /// <para>Later calls do nothing. The column must already belong to a <see cref="DataGridView"/>.</para>
    /// </remarks>
    public void CalcMaxValue()
    {
        if (needsRecalc)
        {
            int colIndex = this.DisplayIndex;
            for (int rowIndex = 0; rowIndex < this.DataGridView.Rows.Count; rowIndex++)
            {
                var row = this.DataGridView.Rows[rowIndex];

                try
                { MaxValue = Math.Max(MaxValue, Convert.ToInt64(row.Cells[colIndex].Value)); }
                catch
                { MaxValue = 1; }
            }
            needsRecalc = false;
        }
    }
}
