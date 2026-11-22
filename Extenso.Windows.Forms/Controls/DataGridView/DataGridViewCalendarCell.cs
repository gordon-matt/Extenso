namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Displays a <see cref="DateTime"/> in a <see cref="DataGridView"/> cell and edits it with a <see cref="DateTimePicker"/>.
/// </summary>
/// <remarks>
/// The display format is taken from <see cref="DataGridViewCalendarColumnDateFormat"/> when the cell is constructed.
/// <see cref="DataGridViewCalendarColumn.ShowCheckBox"/> and <see cref="DataGridViewCalendarColumn.ShowUpDown"/> are applied only when editing begins.
/// </remarks>
public class DataGridViewCalendarCell : DataGridViewTextBoxCell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewCalendarCell"/> class and applies <see cref="DataGridViewCalendarColumnDateFormat"/> to <see cref="DataGridViewCell.Style"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="DateTimePickerFormat.Long"/> uses the current culture's long date pattern,
    /// <see cref="DateTimePickerFormat.Short"/> uses the short date pattern,
    /// and <see cref="DateTimePickerFormat.Time"/> uses the short time pattern.
    /// <see cref="DateTimePickerFormat.Custom"/> uses <see cref="DataGridViewCalendarColumnDateFormat.CustomFormat"/>.
    /// Any other value leaves the style format unchanged.
    /// </remarks>
    public DataGridViewCalendarCell() : base()
    {
        switch (DataGridViewCalendarColumnDateFormat.DateTimePickerFormat)
        {
            case DateTimePickerFormat.Long:
                //this.Style.Format = "MMMM dd, yyyy";
                this.Style.Format = System.Globalization.DateTimeFormatInfo.CurrentInfo.LongDatePattern;
                break;

            case DateTimePickerFormat.Short:
                //this.Style.Format = "d/M/yyyy";
                this.Style.Format = System.Globalization.DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
                break;

            case DateTimePickerFormat.Time:
                //this.Style.Format = "hh:mm";
                this.Style.Format = System.Globalization.DateTimeFormatInfo.CurrentInfo.ShortTimePattern;
                break;

            case DateTimePickerFormat.Custom:
                this.Style.Format = DataGridViewCalendarColumnDateFormat.CustomFormat;
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// Gets the default value for a new row, which is <see langword="null"/>.
    /// </summary>
    public override object DefaultNewRowValue
        // Use the current date and time as the default value.
        => null;

    /// <summary>
    /// Gets the type of the <see cref="DateTimePicker"/> editing control hosted by the cell.
    /// </summary>
    public override Type EditType
        // Return the type of the editing contol that CalendarCell uses.
        => typeof(DataGridViewCalendarEditingControl);

    /// <summary>
    /// Gets the data type of values stored in the cell, which is <see cref="DateTime"/>.
    /// </summary>
    public override Type ValueType
        // Return the type of the value that CalendarCell contains.
        => typeof(DateTime);

    /// <summary>
    /// Configures the date-picker editing control from the owning <see cref="DataGridViewCalendarColumn"/> and assigns the cell value.
    /// </summary>
    /// <param name="rowIndex">The index of the row being edited.</param>
    /// <param name="initialFormattedValue">The formatted value supplied by the grid. This implementation assigns <see cref="DataGridViewCell.Value"/> instead.</param>
    /// <param name="dataGridViewCellStyle">The style passed to the base implementation.</param>
    /// <remarks>
    /// The method copies <see cref="DataGridViewCalendarColumn.ShowCheckBox"/> and <see cref="DataGridViewCalendarColumn.ShowUpDown"/>,
    /// sets the editing control's value from the cell, and applies <see cref="DataGridViewCalendarColumnDateFormat"/>.
    /// Any exception raised while assigning the value or format is ignored.
    /// </remarks>
    public override void InitializeEditingControl(int rowIndex, object initialFormattedValue,
                                DataGridViewCellStyle dataGridViewCellStyle)
    {
        // Set the value of the editing control to the current cell value.
        base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
        var dataGridViewCalendarEditingControl = DataGridView.EditingControl as DataGridViewCalendarEditingControl;

        dataGridViewCalendarEditingControl.ShowCheckBox = (DataGridView.Columns[ColumnIndex] as DataGridViewCalendarColumn).ShowCheckBox;
        dataGridViewCalendarEditingControl.ShowUpDown = (DataGridView.Columns[ColumnIndex] as DataGridViewCalendarColumn).ShowUpDown;

        try
        {
            dataGridViewCalendarEditingControl.Value = (DateTime)this.Value;

            switch (DataGridViewCalendarColumnDateFormat.DateTimePickerFormat)
            {
                case DateTimePickerFormat.Long:
                    dataGridViewCalendarEditingControl.Format = DateTimePickerFormat.Long;
                    break;

                case DateTimePickerFormat.Short:
                    dataGridViewCalendarEditingControl.Format = DateTimePickerFormat.Short;
                    break;

                case DateTimePickerFormat.Time:
                    dataGridViewCalendarEditingControl.Format = DateTimePickerFormat.Time;
                    break;

                case DateTimePickerFormat.Custom:
                    dataGridViewCalendarEditingControl.Format = DateTimePickerFormat.Custom;
                    dataGridViewCalendarEditingControl.CustomFormat = DataGridViewCalendarColumnDateFormat.CustomFormat;
                    break;

                default:
                    break;
            }
        }
        catch   //ArgumentOutOfRangeException
        //InvalidCastException
        {
        }
    }
}
