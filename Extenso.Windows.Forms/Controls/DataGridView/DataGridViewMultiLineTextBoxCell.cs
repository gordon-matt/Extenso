namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Displays text in a <see cref="DataGridView"/> cell and edits it with a multiline <see cref="TextBox"/>.
/// </summary>
public class DataGridViewMultiLineTextBoxCell : DataGridViewTextBoxCell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewMultiLineTextBoxCell"/> class.
    /// </summary>
    public DataGridViewMultiLineTextBoxCell()
        : base()
    {
    }

    /// <summary>
    /// Gets the default value for a new row, which is <see langword="null"/>.
    /// </summary>
    public override object DefaultNewRowValue =>
            // Use the current date and time as the default value.
            null;

    /// <summary>
    /// Gets the type of the multiline <see cref="TextBox"/> editing control hosted by the cell.
    /// </summary>
    public override Type EditType =>
            // Return the type of the editing contol that DataGridViewMultiLineTextBoxCell uses.
            typeof(DataGridViewMultiLineTextBoxEditingControl);

    /// <summary>
    /// Gets the data type of values stored in the cell, which is <see cref="string"/>.
    /// </summary>
    public override Type ValueType =>
            // Return the type of the value that DataGridViewMultiLineTextBoxCell contains.
            typeof(string);

    /// <summary>
    /// Copies the owning column's multiline and word-wrap settings onto the editing control and assigns the cell text.
    /// </summary>
    /// <param name="rowIndex">The index of the row being edited.</param>
    /// <param name="initialFormattedValue">The formatted value supplied by the grid. This implementation assigns <see cref="DataGridViewCell.Value"/> instead.</param>
    /// <param name="dataGridViewCellStyle">The style passed to the base implementation.</param>
    /// <remarks>
    /// The column values are also written to <see cref="DataGridViewMultiLineTextBoxOptions"/>.
    /// Any exception raised while converting <see cref="DataGridViewCell.Value"/> to text is ignored, and the editing control keeps its current text.
    /// </remarks>
    public override void InitializeEditingControl(int rowIndex, object
                    initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
    {
        // Set the value of the editing control to the current cell value.
        base.InitializeEditingControl(rowIndex, initialFormattedValue,
            dataGridViewCellStyle);
        var ctl =
            DataGridView.EditingControl as DataGridViewMultiLineTextBoxEditingControl;

        DataGridViewMultiLineTextBoxOptions.multiline =
            (this.DataGridView.Columns[this.ColumnIndex] as DataGridViewMultiLineTextBoxColumn).MultiLine;
        DataGridViewMultiLineTextBoxOptions.wordwrap =
            (this.DataGridView.Columns[this.ColumnIndex] as DataGridViewMultiLineTextBoxColumn).WordWrap;

        ctl.Multiline = DataGridViewMultiLineTextBoxOptions.multiline;
        ctl.WordWrap = DataGridViewMultiLineTextBoxOptions.wordwrap;

        try
        {
            ctl.Text = this.Value.ToString();
        }
        catch (Exception)
        {
        }
    }
}
