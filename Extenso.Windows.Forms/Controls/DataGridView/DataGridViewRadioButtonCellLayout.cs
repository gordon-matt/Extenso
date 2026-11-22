//Source: http://msdn2.microsoft.com/en-us/library/aa730882(VS.80).aspx

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Tracks the radio buttons, scroll buttons, and item range currently laid out for a <see cref="DataGridViewRadioButtonCell"/>.
/// </summary>
internal class DataGridViewRadioButtonCellLayout
{
    private Rectangle contentBounds;
    private Point downButtonLocation;
    private Point firstDisplayedItemLocation;
    private Size radioButtonsSize;
    private Size scrollButtonsSize;
    private Point upButtonLocation;

    public DataGridViewRadioButtonCellLayout()
    {
    }

    /// <summary>
    /// Gets or sets the bounds of the radio buttons for the displayed items.
    /// </summary>
    public Rectangle ContentBounds
    {
        get => this.contentBounds;
        set => this.contentBounds = value;
    }

    /// <summary>
    /// Gets or sets the number of displayed items, including an item that is only partly visible.
    /// </summary>
    public int DisplayedItemsCount { get; set; }

    /// <summary>
    /// Gets or sets the location of the down scroll button.
    /// </summary>
    public Point DownButtonLocation
    {
        get => this.downButtonLocation;
        set => this.downButtonLocation = value;
    }

    /// <summary>
    /// Gets or sets the index of the first displayed item.
    /// </summary>
    public int FirstDisplayedItemIndex { get; set; }

    /// <summary>
    /// Gets or sets the location of the topmost displayed item.
    /// </summary>
    public Point FirstDisplayedItemLocation
    {
        get => this.firstDisplayedItemLocation;
        set => this.firstDisplayedItemLocation = value;
    }

    /// <summary>
    /// Gets or sets the size of the radio-button glyphs.
    /// </summary>
    public Size RadioButtonsSize
    {
        get => this.radioButtonsSize;
        set => this.radioButtonsSize = value;
    }

    /// <summary>
    /// Gets or sets the size of the scroll buttons.
    /// </summary>
    public Size ScrollButtonsSize
    {
        get => this.scrollButtonsSize;
        set => this.scrollButtonsSize = value;
    }

    /// <summary>
    /// Gets or sets a value indicating whether the scroll buttons are shown.
    /// </summary>
    public bool ScrollingNeeded { get; set; }

    /// <summary>
    /// Gets or sets the number of items that are fully visible.
    /// </summary>
    public int TotallyDisplayedItemsCount { get; set; }

    /// <summary>
    /// Gets or sets the location of the up scroll button.
    /// </summary>
    public Point UpButtonLocation
    {
        get => this.upButtonLocation;
        set => this.upButtonLocation = value;
    }
}
