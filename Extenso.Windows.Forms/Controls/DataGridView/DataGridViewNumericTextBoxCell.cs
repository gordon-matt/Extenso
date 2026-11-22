namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Displays text in a <see cref="DataGridView"/> cell and edits it with a <see cref="NumericTextBox"/>.
/// </summary>
/// <remarks>The stored value is a <see cref="string"/>. The editing control rejects non-numeric keystrokes.</remarks>
public class DataGridViewNumericTextBoxCell : DataGridViewTextBoxCell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewNumericTextBoxCell"/> class.
    /// </summary>
    public DataGridViewNumericTextBoxCell()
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
    /// Gets the type of the <see cref="NumericTextBox"/> editing control hosted by the cell.
    /// </summary>
    public override Type EditType =>
            // Return the type of the editing contol that  DataGridViewNumericTextBoxCell uses.
            typeof(DataGridViewNumericTextBoxEditingControl);

    /// <summary>
    /// Gets the data type of values stored in the cell, which is <see cref="string"/>.
    /// </summary>
    public override Type ValueType =>
            // Return the type of the value that  DataGridViewNumericTextBoxCell contains.
            typeof(string);

    /// <summary>
    /// Assigns the cell value to the <see cref="NumericTextBox"/> editing control.
    /// </summary>
    /// <param name="rowIndex">The index of the row being edited.</param>
    /// <param name="initialFormattedValue">The formatted value supplied by the grid. This implementation assigns <see cref="DataGridViewCell.Value"/> instead.</param>
    /// <param name="dataGridViewCellStyle">The style passed to the base implementation.</param>
    /// <remarks>Any exception raised while converting <see cref="DataGridViewCell.Value"/> to text is ignored, and the editing control keeps its current text.</remarks>
    public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
    {
        // Set the value of the editing control to the current cell value.
        base.InitializeEditingControl(rowIndex, initialFormattedValue,
            dataGridViewCellStyle);
        var ctl =
           DataGridView.EditingControl as DataGridViewNumericTextBoxEditingControl;

        try
        {
            ctl.Text = this.Value.ToString();
        }
        catch (Exception)
        {
        }
    }
}
