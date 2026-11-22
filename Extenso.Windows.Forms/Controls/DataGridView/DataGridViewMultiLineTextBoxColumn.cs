using System.ComponentModel;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Hosts <see cref="DataGridViewMultiLineTextBoxCell"/> cells that edit text in a multiline <see cref="TextBox"/>.
/// </summary>
public class DataGridViewMultiLineTextBoxColumn : DataGridViewColumn
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewMultiLineTextBoxColumn"/> class whose template is a <see cref="DataGridViewMultiLineTextBoxCell"/>.
    /// </summary>
    public DataGridViewMultiLineTextBoxColumn()
        : base(new DataGridViewMultiLineTextBoxCell())
    {
    }

    /// <summary>
    /// Gets or sets the template used to create cells for the column.
    /// </summary>
    /// <exception cref="InvalidCastException">
    /// Thrown when the assigned value is not <see langword="null"/> and a <see cref="DataGridViewMultiLineTextBoxCell"/> is not assignment-compatible with that value's runtime type.
    /// The exception message is "Must be a MultiLineTextBoxCell".
    /// </exception>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override DataGridViewCell CellTemplate
    {
        get => base.CellTemplate;
        set
        {
            // Ensure that the cell used for the template is a MultiLineTextBoxCell.
            if (value != null &&
                !value.GetType().IsAssignableFrom(typeof(DataGridViewMultiLineTextBoxCell)))
            {
                throw new InvalidCastException("Must be a MultiLineTextBoxCell");
            }
            base.CellTemplate = value;
        }
    }

    #region MultiLine Options

    /// <summary>
    /// Gets or sets a value indicating whether the editing control accepts more than one line.
    /// </summary>
    /// <remarks>The cell copies this value onto the editing control, and into <see cref="DataGridViewMultiLineTextBoxOptions.multiline"/>, when editing begins.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool MultiLine { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the editing control wraps text onto the next line.
    /// </summary>
    /// <remarks>The cell copies this value onto the editing control, and into <see cref="DataGridViewMultiLineTextBoxOptions.wordwrap"/>, when editing begins.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool WordWrap { get; set; }

    /// <summary>
    /// Creates a copy of the column, including <see cref="MultiLine"/> and <see cref="WordWrap"/>.
    /// </summary>
    /// <returns>The cloned column.</returns>
    public override object Clone()
    {
        var col =
            (DataGridViewMultiLineTextBoxColumn)base.Clone();
        col.MultiLine = this.MultiLine;
        col.WordWrap = this.WordWrap;
        return col;
    }

    #endregion MultiLine Options
}
