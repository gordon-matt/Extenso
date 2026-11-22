namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Stores the date format that <see cref="DataGridViewCalendarCell"/> and its editing control read when they are created.
/// </summary>
/// <remarks>
/// Every calendar column shares these values.
/// Setting <see cref="DataGridViewCalendarColumn.CustomFormat"/> or <see cref="DataGridViewCalendarColumn.DateTimePickerFormat"/> overwrites them.
/// </remarks>
public static class DataGridViewCalendarColumnDateFormat
{
    /// <summary>
    /// Gets or sets the custom format string used when <see cref="DateTimePickerFormat"/> is <see cref="System.Windows.Forms.DateTimePickerFormat.Custom"/>.
    /// </summary>
    public static string CustomFormat { get; set; }

    /// <summary>
    /// Gets or sets the format applied to a new calendar cell and its editing control.
    /// </summary>
    /// <remarks>
    /// The default value is 0, which is not one of the named <see cref="System.Windows.Forms.DateTimePickerFormat"/> values.
    /// A calendar cell leaves its style format unchanged for that default.
    /// </remarks>
    public static DateTimePickerFormat DateTimePickerFormat { get; set; }
}
