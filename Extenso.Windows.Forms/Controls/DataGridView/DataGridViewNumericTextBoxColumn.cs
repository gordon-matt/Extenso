using System.ComponentModel;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Hosts <see cref="DataGridViewNumericTextBoxCell"/> cells that edit text with a <see cref="NumericTextBox"/>.
/// </summary>
public class DataGridViewNumericTextBoxColumn : DataGridViewColumn
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewNumericTextBoxColumn"/> class whose template is a <see cref="DataGridViewNumericTextBoxCell"/>.
    /// </summary>
    public DataGridViewNumericTextBoxColumn()
        : base(new DataGridViewNumericTextBoxCell())
    {
    }

    /// <summary>
    /// Gets or sets the template used to create cells for the column.
    /// </summary>
    /// <exception cref="InvalidCastException">
    /// Thrown when the assigned value is not <see langword="null"/> and a <see cref="DataGridViewNumericTextBoxCell"/> is not assignment-compatible with that value's runtime type.
    /// The exception message is "Must be a NumericTextBoxCell".
    /// </exception>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override DataGridViewCell CellTemplate
    {
        get => base.CellTemplate;
        set
        {
            // Ensure that the cell used for the template is a NumericTextBoxCell.
            if (value != null &&
                !value.GetType().IsAssignableFrom(typeof(DataGridViewNumericTextBoxCell)))
            {
                throw new InvalidCastException("Must be a NumericTextBoxCell");
            }
            base.CellTemplate = value;
        }
    }

    /// <inheritdoc/>
    public override object Clone()
    {
        var col = (DataGridViewNumericTextBoxColumn)base.Clone();
        return col;
    }
}
