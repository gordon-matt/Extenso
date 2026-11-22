using System.ComponentModel;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Hosts <see cref="DataGridViewCalendarCell"/> cells that edit a <see cref="DateTime"/> with a <see cref="DateTimePicker"/>.
/// </summary>
public class DataGridViewCalendarColumn : DataGridViewColumn
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewCalendarColumn"/> class whose template is a <see cref="DataGridViewCalendarCell"/>.
    /// </summary>
    public DataGridViewCalendarColumn() : base(new DataGridViewCalendarCell())
    {
    }

    /// <summary>
    /// Gets or sets the template used to create cells for the column.
    /// </summary>
    /// <exception cref="InvalidCastException">
    /// Thrown when the assigned value is not <see langword="null"/> and a <see cref="DataGridViewCalendarCell"/> is not assignment-compatible with that value's runtime type.
    /// The exception message is "Must be a CalendarCell".
    /// </exception>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override DataGridViewCell CellTemplate
    {
        get => base.CellTemplate;
        set
        {
            // Ensure that the cell used for the template is a CalendarCell.
            if (value != null && !value.GetType().IsAssignableFrom(typeof(DataGridViewCalendarCell)))
            { throw new InvalidCastException("Must be a CalendarCell"); }
            base.CellTemplate = value;
        }
    }

    /// <summary>
    /// Gets or sets the custom format string used when <see cref="DateTimePickerFormat"/> is <see cref="System.Windows.Forms.DateTimePickerFormat.Custom"/>.
    /// </summary>
    /// <remarks>The setter also assigns <see cref="DataGridViewCalendarColumnDateFormat.CustomFormat"/>, which is shared by every calendar column.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string CustomFormat
    {
        get => field;
        set
        {
            field = value;
            DataGridViewCalendarColumnDateFormat.CustomFormat = field;
        }
    }

    /// <summary>
    /// Gets or sets the <see cref="DateTimePicker"/> format used while a cell in the column is edited.
    /// </summary>
    /// <remarks>The setter also assigns <see cref="DataGridViewCalendarColumnDateFormat.DateTimePickerFormat"/>, which is shared by every calendar column.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DateTimePickerFormat DateTimePickerFormat
    {
        get => field;
        set
        {
            field = value;
            DataGridViewCalendarColumnDateFormat.DateTimePickerFormat = field;
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the editing control shows a check box.
    /// </summary>
    /// <remarks><see cref="DataGridViewCalendarCell"/> copies this value to the editing control when editing begins.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowCheckBox { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the editing control uses up-down buttons instead of a drop-down calendar.
    /// </summary>
    /// <remarks><see cref="DataGridViewCalendarCell"/> copies this value to the editing control when editing begins.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowUpDown { get; set; }

    /// <summary>
    /// Creates a copy of the column, including <see cref="ShowCheckBox"/>, <see cref="ShowUpDown"/>, <see cref="DateTimePickerFormat"/>, and <see cref="CustomFormat"/>.
    /// </summary>
    /// <returns>The cloned column.</returns>
    /// <remarks>Copying the format properties updates <see cref="DataGridViewCalendarColumnDateFormat"/>.</remarks>
    public override object Clone()
    {
        var dataGridViewCalendarColumn = (DataGridViewCalendarColumn)base.Clone();
        dataGridViewCalendarColumn.ShowCheckBox = ShowCheckBox;
        dataGridViewCalendarColumn.ShowUpDown = ShowUpDown;
        dataGridViewCalendarColumn.DateTimePickerFormat = DateTimePickerFormat;
        dataGridViewCalendarColumn.CustomFormat = CustomFormat;
        return dataGridViewCalendarColumn;
    }
}
