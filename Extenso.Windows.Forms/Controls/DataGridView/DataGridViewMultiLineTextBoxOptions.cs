namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Stores the multiline and word-wrap flags copied from a <see cref="DataGridViewMultiLineTextBoxColumn"/> when a cell starts editing.
/// </summary>
public class DataGridViewMultiLineTextBoxOptions
{
    /// <summary>
    /// Holds the multiline flag most recently copied from the column being edited.
    /// </summary>
    /// <remarks>The multiline editing control reads this field when it is constructed, and the cell also assigns the flag directly when editing begins.</remarks>
    public static bool multiline = false;

    /// <summary>
    /// Holds the word-wrap flag most recently copied from the column being edited.
    /// </summary>
    /// <remarks>The multiline editing control reads this field when it is constructed, and the cell also assigns the flag directly when editing begins.</remarks>
    public static bool wordwrap = false;
}
