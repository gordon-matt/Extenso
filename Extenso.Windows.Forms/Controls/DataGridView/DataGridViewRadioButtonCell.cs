//Source: http://msdn2.microsoft.com/en-us/library/aa730882(VS.80).aspx
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms.VisualStyles;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Displays a list of radio buttons in a <see cref="DataGridView"/> cell and stores the selected item.
/// </summary>
/// <remarks>
/// The cell derives from <see cref="DataGridViewComboBoxCell"/>, so it uses that type's item collection, data source, display member, and value member.
/// <see cref="EditType"/> is <see langword="null"/>. The cell implements <see cref="IDataGridViewEditingCell"/> and edits in place instead of hosting an editing control.
/// At most <see cref="MaxDisplayedItems"/> buttons are visible; the cell paints scroll buttons when more items exist.
/// </remarks>
[DebuggerDisplay("ColumnIndex = {ColumnIndex}, RowIndex = {RowIndex}")]
public class DataGridViewRadioButtonCell : DataGridViewComboBoxCell, IDataGridViewEditingCell
{
    // default value of MaxDisplayedItems property
    internal const int DATAGRIDVIEWRADIOBUTTONCELL_defaultMaxDisplayedItems = 3;

    // 4 pixels of margin on the top and bottom of error icons
    private const byte DATAGRIDVIEWRADIOBUTTONCELL_iconMarginHeight = 4;

    // 4 pixels of margin on the left and right of error icons
    private const byte DATAGRIDVIEWRADIOBUTTONCELL_iconMarginWidth = 4;

    // all icons are 11 pixels tall by default
    private const byte DATAGRIDVIEWRADIOBUTTONCELL_iconsHeight = 11;

    // all icons are 12 pixels wide by default
    private const byte DATAGRIDVIEWRADIOBUTTONCELL_iconsWidth = 12;

    // blank pixels around each radio button entry
    private const byte DATAGRIDVIEWRADIOBUTTONCELL_margin = 2;

    private const int DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton = -2;

    // codes used for the mouseLocationCode static variable:
    private const int DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric = -3;

    // mouse is over bottom scroll button
    private const int DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton = -1;

    private static int mouseLocationCode = DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric;

    private CurrencyManager dataManager;

    private bool dataSourceInitializedHookedUp;

    private PropertyDescriptor displayMemberProperty;

    private int focusedItemIndex;

    private bool handledKeyDown;

    private readonly DataGridViewRadioButtonCellLayout layout;

    // Currency manager for the cell's DataSource
    private int maxDisplayedItems;

    // Indicates whether the cell handled the key down notification
    private bool mouseUpHooked;

    // Index of the focused radio button entry
    private int pressedItemIndex;

    // Maximum number of radio buttons displayed by the cell
    private int selectedItemIndex;

    // Index of the currently selected radio button entry
    // Index of the currently pressed radio button entry
    // Indicates whether the DataSource's Initialized event is listened to
    private bool valueChanged;

    // Property descriptor for the DisplayMember property
    private PropertyDescriptor valueMemberProperty;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewRadioButtonCell"/> class with no selected item and at most three radio buttons visible.
    /// </summary>
    public DataGridViewRadioButtonCell()
    {
        this.maxDisplayedItems = DATAGRIDVIEWRADIOBUTTONCELL_defaultMaxDisplayedItems;
        this.layout = new DataGridViewRadioButtonCellLayout();
        this.selectedItemIndex = -1;
        this.focusedItemIndex = -1;
        this.pressedItemIndex = -1;
    }

    /// <summary>
    /// Convenient enumeration using privately for calculating preferred cell sizes.
    /// </summary>
    private enum DataGridViewRadioButtonFreeDimension
    {
        Both,
        Height,
        Width
    }

    // mouse is over top scroll button

    // represents the current layout information of the cell
    // -3 no particular location
    // -2 mouse over bottom scroll button
    // -1 mouse over top scroll button
    // 0-N mouse over radio button glyph

    // Property descriptor for the ValueMember property
    // Stores whether the cell's value was changed since it became the current cell
    // Indicates whether the cell listens to the grid's MouseUp event
    // Implementation of the IDataGridViewEditingCell interface starts here.

    /// <inheritdoc />
    public override object DataSource
    {
        get => base.DataSource;
        set
        {
            if (this.DataSource != value)
            {
                // Invalidate the currency manager
                this.DataManager = null;

                if (this.DataSource is ISupportInitializeNotification dsInit && this.dataSourceInitializedHookedUp)
                {
                    // If we previously hooked the datasource's ISupportInitializeNotification
                    // Initialized event, then unhook it now (we don't always hook this event,
                    // only if we needed to because the datasource was previously uninitialized)
                    dsInit.Initialized -= new EventHandler(DataSource_Initialized);
                    this.dataSourceInitializedHookedUp = false;
                }

                base.DataSource = value;

                // Update the displayMemberProperty and valueMemberProperty members.
                try
                {
                    InitializeDisplayMemberPropertyDescriptor(this.DisplayMember);
                }
                catch
                {
                    Debug.Assert(this.DisplayMember != null && this.DisplayMember.Length > 0);
                    InitializeDisplayMemberPropertyDescriptor(null);
                }

                try
                {
                    InitializeValueMemberPropertyDescriptor(this.ValueMember);
                }
                catch
                {
                    Debug.Assert(this.ValueMember != null && this.ValueMember.Length > 0);
                    InitializeValueMemberPropertyDescriptor(null);
                }

                if (value == null)
                {
                    InitializeDisplayMemberPropertyDescriptor(null);
                    InitializeValueMemberPropertyDescriptor(null);
                }
            }
        }
    }

    /// <inheritdoc />
    public override string DisplayMember
    {
        get => base.DisplayMember;
        set
        {
            base.DisplayMember = value;
            InitializeDisplayMemberPropertyDescriptor(value);
        }
    }

    /// <summary>
    /// Gets or sets the formatted value of the item selected while the cell is editing.
    /// </summary>
    /// <remarks>
    /// The getter returns the same value as <see cref="GetEditingCellFormattedValue"/>.
    /// The setter selects the item whose display value equals the assigned value.
    /// An empty string clears the selection.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when <see cref="DataGridViewCell.FormattedValueType"/> is <see langword="null"/>,
    /// when the value is <see langword="null"/> or is not assignment-compatible with that type,
    /// or when no item has a matching display value.
    /// </exception>
    public virtual object EditingCellFormattedValue
    {
        get => GetEditingCellFormattedValue(DataGridViewDataErrorContexts.Formatting);
        set
        {
            if (this.FormattedValueType == null)
            {
                throw new ArgumentException("FormattedValueType property of a cell cannot be null.");
            }
            if (value == null || !this.FormattedValueType.IsAssignableFrom(value.GetType()))
            {
                // Assigned formatted value may not be of the good type, in cases where the app
                // is feeding wrong values to the cell in virtual / databound mode.
                throw new ArgumentException("The value provided for the DataGridViewRadioButtonCell has the wrong type.");
            }

            // Try to locate the item that corresponds to the 'value' provided.
            for (int itemIndex = 0; itemIndex < this.Items.Count; itemIndex++)
            {
                object item = this.Items[itemIndex];
                object displayValue = GetItemDisplayValue(item);
                if (value.Equals(displayValue))
                {
                    // 'value' was found. It becomes the new selected item.
                    this.selectedItemIndex = itemIndex;
                    return;
                }
            }

            string strValue = value as string;
            if (strValue == string.Empty)
            {
                // Special case the empty string situation - reset the selected item
                this.selectedItemIndex = -1;
                return;
            }

            // 'value' could not be matched against an item in the Items collection.
            throw new ArgumentException();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the selected item has changed.
    /// </summary>
    public virtual bool EditingCellValueChanged
    {
        get => this.valueChanged;
        set => this.valueChanged = value;
    }

    /// <summary>
    /// Gets the type of the hosted editing control. This cell returns <see langword="null"/> because it edits in place.
    /// </summary>
    public override Type EditType =>
            // Return null since no editing control is used for the editing experience.
            null;

    /// <summary>
    /// Gets or sets the maximum number of radio buttons displayed in the cell.
    /// </summary>
    /// <remarks>
    /// The default is 3. The value must be from 1 through 100.
    /// Setting the property invalidates the cell, or the whole column when this instance is the column template.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than 1 or greater than 100.</exception>
    [
        DefaultValue(DATAGRIDVIEWRADIOBUTTONCELL_defaultMaxDisplayedItems)
    ]
    public int MaxDisplayedItems
    {
        get => this.maxDisplayedItems;
        set
        {
            if (value is < 1 or > 100)
            {
                throw new ArgumentOutOfRangeException("MaxDisplayedItems");
            }
            this.maxDisplayedItems = value;

            if (this.DataGridView != null && !this.DataGridView.IsDisposed && !this.DataGridView.Disposing)
            {
                if (this.RowIndex == -1)
                {
                    // Invalidate and autosize column
                    this.DataGridView.InvalidateColumn(this.ColumnIndex);

                    // TODO: Add code to autosize the cell's column, the rows, the column headers
                    // and the row headers depending on their autosize settings.
                    // The DataGridView control does not expose a public method that takes care of this.
                }
                else
                {
                    // The DataGridView control exposes a public method called UpdateCellValue
                    // that invalidates the cell so that it gets repainted and also triggers all
                    // the necessary autosizing: the cell's column and/or row, the column headers
                    // and the row headers are autosized depending on their autosize settings.
                    this.DataGridView.UpdateCellValue(this.ColumnIndex, this.RowIndex);
                }
            }
        }
    }

    /// <inheritdoc />
    public override string ValueMember
    {
        get => base.ValueMember;
        set
        {
            base.ValueMember = value;
            InitializeValueMemberPropertyDescriptor(value);
        }
    }

    /// <summary>
    /// Called internally by the DataGridViewRadioButtonColumn class to avoid the invalidation
    /// done by the MaxDisplayedItems setter above (for performance reasons).
    /// </summary>
    internal int MaxDisplayedItemsInternal
    {
        set
        {
            Debug.Assert(value is >= 1 and <= 100);
            this.maxDisplayedItems = value;
        }
    }

    /// <summary>
    /// Stores the CurrencyManager associated to the cell's DataSource
    /// </summary>
    private CurrencyManager DataManager
    {
        get
        {
            var cm = this.dataManager;
            if (cm == null && this.DataSource != null && this.DataGridView != null &&
                this.DataGridView.BindingContext != null && !(this.DataSource == Convert.DBNull))
            {
                if (this.DataSource is ISupportInitializeNotification dsInit && !dsInit.IsInitialized)
                {
                    // The datasource is not ready yet. Attaching to its Initialized event to be notified
                    // when it's finally ready
                    if (!this.dataSourceInitializedHookedUp)
                    {
                        dsInit.Initialized += new EventHandler(DataSource_Initialized);
                        this.dataSourceInitializedHookedUp = true;
                    }
                }
                else
                {
                    cm = (CurrencyManager)this.DataGridView.BindingContext[this.DataSource];
                    this.DataManager = cm;
                }
            }
            return cm;
        }
        set => this.dataManager = value;
    }

    // Implementation of the IDataGridViewEditingCell interface stops here.
    /// <summary>
    /// Utility function that returns the standard thickness (in pixels) of the four borders of the cell.
    /// </summary>
    private Rectangle StandardBorderWidths
    {
        get
        {
            if (this.DataGridView != null)
            {
                DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStylePlaceholder = new(), dgvabsEffective;
                dgvabsEffective = AdjustCellBorderStyle(this.DataGridView.AdvancedCellBorderStyle,
                    dataGridViewAdvancedBorderStylePlaceholder,
                    false /*singleVerticalBorderAdded*/,
                    false /*singleHorizontalBorderAdded*/,
                    false /*isFirstDisplayedColumn*/,
                    false /*isFirstDisplayedRow*/);
                return BorderWidths(dgvabsEffective);
            }
            else
            {
                return Rectangle.Empty;
            }
        }
    }

    /// <summary>
    /// Creates a copy of the cell and copies <see cref="MaxDisplayedItems"/> onto the copy.
    /// </summary>
    /// <returns>A <see cref="DataGridViewRadioButtonCell"/> with the same maximum displayed item count.</returns>
    public override object Clone()
    {
        var dataGridViewCell = base.Clone() as DataGridViewRadioButtonCell;
        if (dataGridViewCell != null)
        {
            dataGridViewCell.MaxDisplayedItems = this.MaxDisplayedItems;
        }
        return dataGridViewCell;
    }

    /// <summary>
    /// Returns the display value of the selected item.
    /// </summary>
    /// <param name="context">The formatting context. This value is not used.</param>
    /// <returns>
    /// The selected item's display value when it is assignment-compatible with <see cref="DataGridViewCell.FormattedValueType"/>;
    /// otherwise, <see langword="null"/>. Also returns <see langword="null"/> when no item is selected.
    /// </returns>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="DataGridViewCell.FormattedValueType"/> is <see langword="null"/>.</exception>
    public virtual object GetEditingCellFormattedValue(DataGridViewDataErrorContexts context)
    {
        if (this.FormattedValueType == null)
        {
            throw new InvalidOperationException("FormattedValueType property of a cell cannot be null.");
        }
        if (this.selectedItemIndex == -1)
        {
            return null;
        }
        object item = this.Items[this.selectedItemIndex];
        object displayValue = GetItemDisplayValue(item);
        // Making sure the returned value has an acceptable type
        return this.FormattedValueType.IsAssignableFrom(displayValue.GetType()) ? displayValue : null;
    }

    /// <summary>
    /// Prepares the cell for editing. This cell has no editing control, so the method does nothing.
    /// </summary>
    /// <param name="selectAll">Ignored. The cell does not change a text selection.</param>
    public virtual void PrepareEditingCellForEdit(bool selectAll)
    {
        // This cell type has nothing to do here.
    }

    /// <inheritdoc />
    protected override bool ContentClickUnsharesRow(DataGridViewCellEventArgs e)
    {
        var ptCurrentCell = this.DataGridView.CurrentCellAddress;
        return ptCurrentCell.X == this.ColumnIndex &&
               ptCurrentCell.Y == e.RowIndex &&
               this.DataGridView.IsCurrentCellInEditMode;
    }

    /// <inheritdoc />
    protected override bool EnterUnsharesRow(int rowIndex, bool throughMouseClick) => this.focusedItemIndex == -1;

    /// <summary>
    /// Returns the bounds of the radio buttons displayed in the cell.
    /// </summary>
    /// <param name="graphics">The graphics context used to measure the layout.</param>
    /// <param name="cellStyle">The style applied to the cell.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <returns>
    /// The bounds of the displayed radio buttons, or <see cref="Rectangle.Empty"/> when the cell has no grid, the row index is negative, or the cell has no owning column.
    /// </returns>
    protected override Rectangle GetContentBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
    {
        if (this.DataGridView == null || rowIndex < 0 || this.OwningColumn == null)
        {
            return Rectangle.Empty;
        }

        // First determine the effective border style of this cell.
        bool singleVerticalBorderAdded = !this.DataGridView.RowHeadersVisible && this.DataGridView.AdvancedCellBorderStyle.All == DataGridViewAdvancedCellBorderStyle.Single;
        bool singleHorizontalBorderAdded = !this.DataGridView.ColumnHeadersVisible && this.DataGridView.AdvancedCellBorderStyle.All == DataGridViewAdvancedCellBorderStyle.Single;
        var dataGridViewAdvancedBorderStylePlaceholder = new DataGridViewAdvancedBorderStyle();

        Debug.Assert(rowIndex > -1 && this.OwningColumn != null);

        var dgvabsEffective = AdjustCellBorderStyle(this.DataGridView.AdvancedCellBorderStyle,
            dataGridViewAdvancedBorderStylePlaceholder,
            singleVerticalBorderAdded,
            singleHorizontalBorderAdded,
            rowIndex == this.DataGridView.Rows.GetFirstRow(DataGridViewElementStates.Displayed) /*isFirstDisplayedRow*/,
            this.ColumnIndex == this.DataGridView.Columns.GetFirstColumn(DataGridViewElementStates.Displayed).Index /*isFirstDisplayedColumn*/);

        // Next determine the state of this cell.
        var rowState = this.DataGridView.Rows.GetRowState(rowIndex);
        var cellState = CellStateFromColumnRowStates(rowState);
        cellState |= this.State;

        // Then the bounds of this cell.
        var cellBounds = new Rectangle(new Point(0, 0), GetSize(rowIndex));

        // Finally compute the layout of the cell and return the resulting content bounds.
        ComputeLayout(graphics,
            cellBounds,
            cellBounds,
            rowIndex,
            cellState,
            null /*formattedValue*/,            // contentBounds is independent of formattedValue
            null /*errorText*/,                 // contentBounds is independent of errorText
            cellStyle,
            dgvabsEffective,
            DataGridViewPaintParts.ContentForeground,
            false /*paint*/);

        return this.layout.ContentBounds;
    }

    /// <summary>
    /// Calculates the size needed to display up to <see cref="MaxDisplayedItems"/> radio buttons and the widest item text.
    /// </summary>
    /// <param name="graphics">The graphics context used to measure the radio glyphs and text.</param>
    /// <param name="cellStyle">The style applied to the cell.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <param name="constraintSize">
    /// The proposed size. A width of 0 requests the preferred width, a height of 0 requests the preferred height, and 0 for both requests both.
    /// </param>
    /// <returns>The preferred size, or a size of (-1, -1) when the cell is not attached to a grid.</returns>
    /// <remarks>
    /// When only the width is requested, room for the scroll buttons is included if the supplied height cannot show every item.
    /// Room for an error icon is included when the grid shows cell errors.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when the cell is attached to a grid and <paramref name="constraintSize"/> has a negative side, or both sides are greater than 0.
    /// </exception>
    protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
    {
        if (this.DataGridView == null)
        {
            return new Size(-1, -1);
        }
        var freeDimension = DataGridViewRadioButtonCell.GetFreeDimensionFromConstraint(constraintSize);
        var borderWidthsRect = this.StandardBorderWidths;
        int borderAndPaddingWidths = borderWidthsRect.Left + borderWidthsRect.Width + cellStyle.Padding.Horizontal;
        int borderAndPaddingHeights = borderWidthsRect.Top + borderWidthsRect.Height + cellStyle.Padding.Vertical;
        int preferredHeight = 0, preferredWidth = 0;
        // Assuming here that all radio button states use the same size.
        var radioButtonGlyphSize = RadioButtonRenderer.GetGlyphSize(graphics, RadioButtonState.CheckedNormal);

        if (freeDimension != DataGridViewRadioButtonFreeDimension.Width)
        {
            preferredHeight = (System.Math.Min(this.Items.Count, this.MaxDisplayedItems) * (System.Math.Max(cellStyle.Font.Height, radioButtonGlyphSize.Height) + DATAGRIDVIEWRADIOBUTTONCELL_margin)) + DATAGRIDVIEWRADIOBUTTONCELL_margin;
            preferredHeight += (2 * DATAGRIDVIEWRADIOBUTTONCELL_margin) + borderAndPaddingHeights;
        }

        if (freeDimension != DataGridViewRadioButtonFreeDimension.Height)
        {
            var flags = TextFormatFlags.Top | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPrefix;

            if (this.Items.Count > 0)
            {
                // Figure out the width of the longest entry
                int maxPreferredItemWidth = -1, preferredItemWidth;
                foreach (object item in this.Items)
                {
                    preferredItemWidth = GetFormattedValue(GetItemValue(item), rowIndex, ref cellStyle, null, null, DataGridViewDataErrorContexts.Formatting | DataGridViewDataErrorContexts.PreferredSize) is string formattedValue
                        ? MeasureTextSize(graphics, formattedValue, cellStyle.Font, flags).Width
                        : MeasureTextSize(graphics, " ", cellStyle.Font, flags).Width;
                    if (preferredItemWidth > maxPreferredItemWidth)
                    {
                        maxPreferredItemWidth = preferredItemWidth;
                    }
                }
                preferredWidth = maxPreferredItemWidth;
            }

            if (freeDimension == DataGridViewRadioButtonFreeDimension.Width)
            {
                var contentSize = new Size(int.MaxValue, constraintSize.Height - borderAndPaddingHeights);
                if (GetScrollingNeeded(graphics, rowIndex, cellStyle, contentSize))
                {
                    // Accommodate the scrolling buttons
                    preferredWidth += ScrollBarRenderer.GetSizeBoxSize(graphics, ScrollBarState.Normal).Width;
                }
            }

            preferredWidth += radioButtonGlyphSize.Width + (5 * DATAGRIDVIEWRADIOBUTTONCELL_margin) + borderAndPaddingWidths;
        }

        if (this.DataGridView.ShowCellErrors)
        {
            // Making sure that there is enough room for the potential error icon
            if (freeDimension != DataGridViewRadioButtonFreeDimension.Height)
            {
                preferredWidth = System.Math.Max(preferredWidth,
                                          borderAndPaddingWidths + (DATAGRIDVIEWRADIOBUTTONCELL_iconMarginWidth * 2) + DATAGRIDVIEWRADIOBUTTONCELL_iconsWidth);
            }
            if (freeDimension != DataGridViewRadioButtonFreeDimension.Width)
            {
                preferredHeight = System.Math.Max(preferredHeight,
                                           borderAndPaddingHeights + (DATAGRIDVIEWRADIOBUTTONCELL_iconMarginHeight * 2) + DATAGRIDVIEWRADIOBUTTONCELL_iconsHeight);
            }
        }

        return new Size(preferredWidth, preferredHeight);
    }

    /// <inheritdoc />
    protected override bool KeyDownUnsharesRow(KeyEventArgs e, int rowIndex)
    {
        if (!e.Alt && !e.Control && !e.Shift)
        {
            if (this.handledKeyDown)
            {
                return true;
            }
            if (e.KeyCode == Keys.Down && this.focusedItemIndex < this.Items.Count - 1)
            {
                return true;
            }
            else if (e.KeyCode == Keys.Up && this.focusedItemIndex > 0)
            {
                return true;
            }
        }
        return false;
    }

    /// <inheritdoc />
    protected override bool KeyUpUnsharesRow(KeyEventArgs e, int rowIndex)
    {
        if (!e.Alt && !e.Control && !e.Shift)
        {
            if (e.KeyCode == Keys.Down && this.focusedItemIndex < this.Items.Count - 1 && this.handledKeyDown)
            {
                return true;
            }
            else if (e.KeyCode == Keys.Up && this.focusedItemIndex > 0 && this.handledKeyDown)
            {
                return true;
            }
        }
        return this.handledKeyDown;
    }

    /// <inheritdoc />
    protected override bool MouseDownUnsharesRow(DataGridViewCellMouseEventArgs e)
    {
        if (this.DataGridView == null)
        {
            return false;
        }
        if (e.Button == MouseButtons.Left)
        {
            int mouseLocationCode = GetMouseLocationCode(this.DataGridView.CreateGraphics(),
                                                         e.RowIndex,
                                                         GetInheritedStyle(null, e.RowIndex, false /* includeColors */),
                                                         e.X,
                                                         e.Y);
            switch (mouseLocationCode)
            {
                case DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric:
                    break;

                case DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton:
                    if (this.layout.FirstDisplayedItemIndex + this.layout.DisplayedItemsCount < this.Items.Count)
                    {
                        return true;
                    }
                    break;

                case DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton:
                    if (this.layout.FirstDisplayedItemIndex > 0)
                    {
                        return true;
                    }
                    break;

                default:
                    if (this.pressedItemIndex != mouseLocationCode + this.layout.FirstDisplayedItemIndex)
                    {
                        return true;
                    }
                    break;
            }
        }
        return false;
    }

    /// <inheritdoc />
    protected override bool MouseLeaveUnsharesRow(int rowIndex) => this.pressedItemIndex != -1 && !this.mouseUpHooked;

    /// <inheritdoc />
    protected override bool MouseUpUnsharesRow(DataGridViewCellMouseEventArgs e) => e.Button == MouseButtons.Left && this.pressedItemIndex != -1;

    /// <summary>
    /// Selects the radio button under the pointer when the cell is current and being edited, and notifies the grid when the selected item changes.
    /// </summary>
    /// <param name="e">The event data for the click.</param>
    protected override void OnContentClick(DataGridViewCellEventArgs e)
    {
        if (this.DataGridView == null)
        {
            return;
        }
        var ptCurrentCell = this.DataGridView.CurrentCellAddress;
        if (ptCurrentCell.X == this.ColumnIndex &&
            ptCurrentCell.Y == e.RowIndex &&
            this.DataGridView.IsCurrentCellInEditMode)
        {
            if (mouseLocationCode >= 0 &&
                UpdateFormattedValue(this.layout.FirstDisplayedItemIndex + mouseLocationCode, e.RowIndex))
            {
                NotifyDataGridViewOfValueChange();
            }
        }
    }

    /// <summary>
    /// Refreshes the display-member and value-member descriptors when the cell is attached to a grid, then calls the base implementation.
    /// </summary>
    protected override void OnDataGridViewChanged()
    {
        if (this.DataGridView != null)
        {
            // Will throw an error if DataGridView is set and a member is invalid
            InitializeDisplayMemberPropertyDescriptor(this.DisplayMember);
            InitializeValueMemberPropertyDescriptor(this.ValueMember);
        }
        base.OnDataGridViewChanged();
    }

    /// <summary>
    /// Focuses the first displayed item when no item has focus, then calls the base implementation.
    /// </summary>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <param name="throughMouseClick"><see langword="true"/> when the cell was entered by a mouse click; otherwise, <see langword="false"/>. This override passes the value to the base method and does not otherwise use it.</param>
    protected override void OnEnter(int rowIndex, bool throughMouseClick)
    {
        if (this.focusedItemIndex == -1)
        {
            this.focusedItemIndex = this.layout.FirstDisplayedItemIndex;
        }
        base.OnEnter(rowIndex, throughMouseClick);
    }

    /// <summary>
    /// Handles an unmodified Up or Down key so the matching key-up can move the selection.
    /// </summary>
    /// <param name="e">The key data. <see cref="KeyEventArgs.Handled"/> is set when Up or Down can move the focused item.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    protected override void OnKeyDown(KeyEventArgs e, int rowIndex)
    {
        if (this.DataGridView == null)
        {
            return;
        }
        if (!e.Alt && !e.Control && !e.Shift)
        {
            if (this.handledKeyDown)
            {
                this.handledKeyDown = false;
            }
            if (e.KeyCode == Keys.Down && this.focusedItemIndex < this.Items.Count - 1)
            {
                this.handledKeyDown = true;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && this.focusedItemIndex > 0)
            {
                this.handledKeyDown = true;
                e.Handled = true;
            }
        }
    }

    /// <summary>
    /// Moves the selection to the adjacent item after an unmodified Up or Down key, scrolls that item into view, and invalidates the cell.
    /// </summary>
    /// <param name="e">The key data. <see cref="KeyEventArgs.Handled"/> is set when the key moves the focused item.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    protected override void OnKeyUp(KeyEventArgs e, int rowIndex)
    {
        if (this.DataGridView == null)
        {
            return;
        }
        if (!e.Alt && !e.Control && !e.Shift && this.handledKeyDown)
        {
            if (e.KeyCode == Keys.Down && this.focusedItemIndex < this.Items.Count - 1)
            {
                // Handle the Down Arrow key
                if (UpdateFormattedValue(this.focusedItemIndex + 1, rowIndex))
                {
                    NotifyDataGridViewOfValueChange();
                }
                else if (this.selectedItemIndex == this.focusedItemIndex + 1)
                {
                    this.focusedItemIndex++;
                }
                if (this.focusedItemIndex >= this.layout.FirstDisplayedItemIndex + this.layout.TotallyDisplayedItemsCount)
                {
                    this.layout.FirstDisplayedItemIndex++;
                }
                while (this.focusedItemIndex < this.layout.FirstDisplayedItemIndex)
                {
                    this.layout.FirstDisplayedItemIndex--;
                }
                this.DataGridView.InvalidateCell(this.ColumnIndex, rowIndex);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && this.focusedItemIndex > 0)
            {
                // Handle the Up Arrow key
                if (UpdateFormattedValue(this.focusedItemIndex - 1, rowIndex))
                {
                    NotifyDataGridViewOfValueChange();
                }
                else if (this.selectedItemIndex == this.focusedItemIndex - 1)
                {
                    this.focusedItemIndex--;
                }
                if (this.focusedItemIndex < this.layout.FirstDisplayedItemIndex)
                {
                    this.layout.FirstDisplayedItemIndex--;
                }
                while (this.focusedItemIndex >= this.layout.FirstDisplayedItemIndex + this.layout.TotallyDisplayedItemsCount)
                {
                    this.layout.FirstDisplayedItemIndex++;
                }
                this.DataGridView.InvalidateCell(this.ColumnIndex, rowIndex);
                e.Handled = true;
            }
        }
        // Always reset the flag that indicates if the KeyDown was handled.
        if (this.handledKeyDown)
        {
            this.handledKeyDown = false;
        }
    }

    /// <summary>
    /// Presses the radio button under the pointer, or scrolls the visible items when a scroll button is pressed with the left button.
    /// </summary>
    /// <param name="e">The mouse event data.</param>
    protected override void OnMouseDown(DataGridViewCellMouseEventArgs e)
    {
        if (this.DataGridView == null)
        {
            return;
        }
        if (e.Button == MouseButtons.Left)
        {
            int mouseLocationCode = GetMouseLocationCode(this.DataGridView.CreateGraphics(),
                                                         e.RowIndex,
                                                         GetInheritedStyle(null, e.RowIndex, false /* includeColors */),
                                                         e.X,
                                                         e.Y);
            switch (mouseLocationCode)
            {
                case DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric:
                    break;

                case DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton:
                    if (this.layout.FirstDisplayedItemIndex + this.layout.TotallyDisplayedItemsCount < this.Items.Count)
                    {
                        // Scroll the entries down.
                        this.layout.FirstDisplayedItemIndex++;
                        this.DataGridView.Invalidate(new Rectangle(this.layout.DownButtonLocation, this.layout.ScrollButtonsSize));
                    }
                    break;

                case DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton:
                    if (this.layout.FirstDisplayedItemIndex > 0)
                    {
                        // Scroll the entries up.
                        this.layout.FirstDisplayedItemIndex--;
                        this.DataGridView.Invalidate(new Rectangle(this.layout.UpButtonLocation, this.layout.ScrollButtonsSize));
                    }
                    break;

                default:
                    if (this.pressedItemIndex != mouseLocationCode + this.layout.FirstDisplayedItemIndex)
                    {
                        // Update the value of the cell.
                        InvalidateItem(this.pressedItemIndex, e.RowIndex);
                        this.pressedItemIndex = mouseLocationCode + this.layout.FirstDisplayedItemIndex;
                        InvalidateItem(this.pressedItemIndex, e.RowIndex);
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// Invalidates the pressed radio glyph when the pointer enters the cell.
    /// </summary>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    protected override void OnMouseEnter(int rowIndex)
    {
        if (this.DataGridView == null)
        {
            return;
        }

        if (this.pressedItemIndex != -1)
        {
            InvalidateRadioGlyph(this.pressedItemIndex, GetInheritedStyle(null, rowIndex, false /* includeColors */));
        }
    }

    /// <summary>
    /// Clears the tracked pointer location and invalidates the glyph or scroll button that was under the pointer.
    /// </summary>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <remarks>
    /// When a radio button is still pressed, the cell subscribes to the grid's mouse-up event so the press can be released outside the cell.
    /// </remarks>
    protected override void OnMouseLeave(int rowIndex)
    {
        if (this.DataGridView == null)
        {
            return;
        }

        int oldMouseLocationCode = mouseLocationCode;
        if (oldMouseLocationCode != DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric)
        {
            mouseLocationCode = DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric;
            if (oldMouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton && this.layout.FirstDisplayedItemIndex > 0)
            {
                this.DataGridView.Invalidate(new Rectangle(this.layout.UpButtonLocation, this.layout.ScrollButtonsSize));
            }
            else if (oldMouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton && this.layout.FirstDisplayedItemIndex + this.layout.DisplayedItemsCount < this.Items.Count)
            {
                this.DataGridView.Invalidate(new Rectangle(this.layout.DownButtonLocation, this.layout.ScrollButtonsSize));
            }
            else if (oldMouseLocationCode >= 0)
            {
                InvalidateRadioGlyph(oldMouseLocationCode + this.layout.FirstDisplayedItemIndex, GetInheritedStyle(null, rowIndex, false /* includeColors */));
            }
        }

        if (this.pressedItemIndex != -1)
        {
            if (!this.mouseUpHooked)
            {
                // Hookup the grid's MouseUp event so that this.pressedItemIndex can be reset when the user releases the mouse button.
                this.DataGridView.MouseUp += new MouseEventHandler(DataGridView_MouseUp);
                this.mouseUpHooked = true;
            }
            InvalidateRadioGlyph(this.pressedItemIndex, GetInheritedStyle(null, rowIndex, false /* includeColors */));
        }
    }

    /// <summary>
    /// Tracks the item or scroll button under the pointer and invalidates the parts whose hot state changed.
    /// </summary>
    /// <param name="e">The mouse event data.</param>
    /// <remarks>Radio glyphs are left unchanged while the row is read-only.</remarks>
    protected override void OnMouseMove(DataGridViewCellMouseEventArgs e)
    {
        if (this.DataGridView == null)
        {
            return;
        }

        var cellStyle = GetInheritedStyle(null, e.RowIndex, false /* includeColors */);
        int oldMouseLocationCode = mouseLocationCode;
        mouseLocationCode = GetMouseLocationCode(this.DataGridView.CreateGraphics(),
                                                 e.RowIndex,
                                                 cellStyle,
                                                 e.X,
                                                 e.Y);
        if (oldMouseLocationCode != mouseLocationCode)
        {
            if ((oldMouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton || mouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton) && this.layout.FirstDisplayedItemIndex > 0)
            {
                this.DataGridView.Invalidate(new Rectangle(this.layout.UpButtonLocation, this.layout.ScrollButtonsSize));
            }
            else if ((oldMouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton || mouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton) && this.layout.FirstDisplayedItemIndex + this.layout.DisplayedItemsCount < this.Items.Count)
            {
                this.DataGridView.Invalidate(new Rectangle(this.layout.DownButtonLocation, this.layout.ScrollButtonsSize));
            }
            else
            {
                if ((this.DataGridView.Rows.SharedRow(e.RowIndex).Cells[e.ColumnIndex].GetInheritedState(e.RowIndex) & DataGridViewElementStates.ReadOnly) != 0)
                {
                    return;
                }
                if (oldMouseLocationCode >= 0)
                {
                    InvalidateRadioGlyph(oldMouseLocationCode + this.layout.FirstDisplayedItemIndex, cellStyle);
                }
                if (mouseLocationCode >= 0)
                {
                    InvalidateRadioGlyph(mouseLocationCode + this.layout.FirstDisplayedItemIndex, cellStyle);
                }
            }
        }
    }

    /// <summary>
    /// Releases the pressed radio button and invalidates it.
    /// </summary>
    /// <param name="e">The mouse event data. Only the left button clears the press.</param>
    protected override void OnMouseUp(DataGridViewCellMouseEventArgs e)
    {
        if (this.DataGridView == null)
        {
            return;
        }
        if (e.Button == MouseButtons.Left && this.pressedItemIndex != -1)
        {
            InvalidateItem(this.pressedItemIndex, e.RowIndex);
            this.pressedItemIndex = -1;
        }
    }

    /// <summary>
    /// Paints the cell as a vertical list of radio buttons, including scroll buttons when not every item fits.
    /// </summary>
    /// <param name="graphics">The graphics surface to draw on.</param>
    /// <param name="clipBounds">The clipping rectangle.</param>
    /// <param name="cellBounds">The bounds of the cell.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <param name="cellState">The state of the cell.</param>
    /// <param name="value">The raw cell value.</param>
    /// <param name="formattedValue">The formatted value used to locate the selected item.</param>
    /// <param name="errorText">The error text to paint when the grid shows cell errors.</param>
    /// <param name="cellStyle">The style applied to the cell.</param>
    /// <param name="advancedBorderStyle">The border style of the cell.</param>
    /// <param name="paintParts">The parts of the cell that the grid asked to paint.</param>
    protected override void Paint(Graphics graphics,
        Rectangle clipBounds,
        Rectangle cellBounds,
        int rowIndex,
        DataGridViewElementStates cellState,
        object value,
        object formattedValue,
        string errorText,
        DataGridViewCellStyle cellStyle,
        DataGridViewAdvancedBorderStyle advancedBorderStyle,
        DataGridViewPaintParts paintParts) => ComputeLayout(graphics,
                      clipBounds,
                      cellBounds,
                      rowIndex,
                      cellState,
                      formattedValue,
                      errorText,
                      cellStyle,
                      advancedBorderStyle,
                      paintParts,
                      true  /*paint*/);

    /// <summary>
    /// Utility function that converts a constraintSize provided to GetPreferredSize into a
    /// DataGridViewRadioButtonFreeDimension enum value.
    /// </summary>
    private static DataGridViewRadioButtonFreeDimension GetFreeDimensionFromConstraint(Size constraintSize) => constraintSize.Width < 0 || constraintSize.Height < 0
            ? throw new ArgumentException("InvalidArgument=Value of '" + constraintSize.ToString() + "' is not valid for 'constraintSize'.")
            : constraintSize.Width == 0
            ? constraintSize.Height == 0 ? DataGridViewRadioButtonFreeDimension.Both : DataGridViewRadioButtonFreeDimension.Width
            : constraintSize.Height == 0
                ? DataGridViewRadioButtonFreeDimension.Height
                : throw new ArgumentException("InvalidArgument=Value of '" + constraintSize.ToString() + "' is not valid for 'constraintSize'.");

    /// <summary>
    /// Helper function that indicates if a paintPart needs to be painted.
    /// </summary>
    private static bool PartPainted(DataGridViewPaintParts paintParts, DataGridViewPaintParts paintPart) => (paintParts & paintPart) != 0;

    /// <summary>
    /// Utility function that returns the cell state inherited from the owning row and column.
    /// </summary>
    private DataGridViewElementStates CellStateFromColumnRowStates(DataGridViewElementStates rowState)
    {
        Debug.Assert(this.DataGridView != null);
        Debug.Assert(this.ColumnIndex >= 0);
        var orFlags = DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected;
        var andFlags = DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible;
        var cellState = this.OwningColumn.State & orFlags;
        cellState |= rowState & orFlags;
        cellState |= this.OwningColumn.State & andFlags & rowState & andFlags;
        return cellState;
    }

    /// <summary>
    /// Computes the layout of the cell and optionally paints it.
    /// </summary>
    private void ComputeLayout(
        Graphics graphics,
        Rectangle clipBounds,
        Rectangle cellBounds,
        int rowIndex,
        DataGridViewElementStates cellState,
        object formattedValue,
        string errorText,
        DataGridViewCellStyle cellStyle,
        DataGridViewAdvancedBorderStyle advancedBorderStyle,
        DataGridViewPaintParts paintParts,
        bool paint)
    {
        if (paint && DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.Border))
        {
            // Paint the borders first
            PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
        }

        // Discard the space taken up by the borders.
        var borderWidths = BorderWidths(advancedBorderStyle);
        var valBounds = cellBounds;
        valBounds.Offset(borderWidths.X, borderWidths.Y);
        valBounds.Width -= borderWidths.Right;
        valBounds.Height -= borderWidths.Bottom;

        SolidBrush backgroundBrush = null;
        try
        {
            var ptCurrentCell = this.DataGridView.CurrentCellAddress;
            bool cellCurrent = ptCurrentCell.X == this.ColumnIndex && ptCurrentCell.Y == rowIndex;
            bool cellSelected = (cellState & DataGridViewElementStates.Selected) != 0;
            bool mouseOverCell = cellBounds.Contains(this.DataGridView.PointToClient(Control.MousePosition));

            backgroundBrush = DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.SelectionBackground) && cellSelected
                ? new SolidBrush(cellStyle.SelectionBackColor)
                : new SolidBrush(cellStyle.BackColor);

            if (paint && DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.Background) && backgroundBrush.Color.A == 255)
            {
                var backgroundRect = valBounds;
                backgroundRect.Intersect(clipBounds);
                graphics.FillRectangle(backgroundBrush, backgroundRect);
            }

            // Discard the space taken up by the padding area.
            if (cellStyle.Padding != Padding.Empty)
            {
                valBounds.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
                valBounds.Width -= cellStyle.Padding.Horizontal;
                valBounds.Height -= cellStyle.Padding.Vertical;
            }

            var errorBounds = valBounds;
            var scrollBounds = valBounds;

            this.layout.ScrollingNeeded = GetScrollingNeeded(graphics, rowIndex, cellStyle, valBounds.Size);

            if (this.layout.ScrollingNeeded)
            {
                this.layout.ScrollButtonsSize = ScrollBarRenderer.GetSizeBoxSize(graphics, ScrollBarState.Normal);
                // Discard the space required for displaying the 2 scroll buttons
                valBounds.Width -= this.layout.ScrollButtonsSize.Width;
            }

            valBounds.Inflate(-DATAGRIDVIEWRADIOBUTTONCELL_margin, -DATAGRIDVIEWRADIOBUTTONCELL_margin);

            // Layout / paint the radio buttons themselves
            this.layout.RadioButtonsSize = RadioButtonRenderer.GetGlyphSize(graphics, RadioButtonState.CheckedNormal);
            this.layout.DisplayedItemsCount = 0;
            this.layout.TotallyDisplayedItemsCount = 0;
            if (valBounds.Width > 0 && valBounds.Height > 0)
            {
                this.layout.FirstDisplayedItemLocation = new Point(valBounds.Left + DATAGRIDVIEWRADIOBUTTONCELL_margin, valBounds.Top + DATAGRIDVIEWRADIOBUTTONCELL_margin);
                int textHeight = cellStyle.Font.Height;
                int itemIndex = this.layout.FirstDisplayedItemIndex;
                var radiosBounds = valBounds;
                while (itemIndex < this.Items.Count &&
                       itemIndex < this.layout.FirstDisplayedItemIndex + this.maxDisplayedItems &&
                       radiosBounds.Height > 0)
                {
                    if (paint && DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.ContentBackground))
                    {
                        var itemRect = radiosBounds;
                        itemRect.Intersect(clipBounds);
                        if (!itemRect.IsEmpty)
                        {
                            bool itemReadOnly = (cellState & DataGridViewElementStates.ReadOnly) != 0;
                            bool itemSelected = false;
                            if (formattedValue != null)
                            {
                                object displayValue = GetItemDisplayValue(this.Items[itemIndex]);
                                if (formattedValue.Equals(displayValue))
                                {
                                    itemSelected = true;
                                }
                            }
                            PaintItem(graphics,
                                      radiosBounds,
                                      rowIndex,
                                      itemIndex,
                                      cellStyle,
                                      itemReadOnly,
                                      itemSelected,
                                      mouseOverCell,
                                      cellCurrent && this.focusedItemIndex == itemIndex && DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.Focus));
                        }
                    }
                    itemIndex++;
                    radiosBounds.Y += textHeight + DATAGRIDVIEWRADIOBUTTONCELL_margin;
                    radiosBounds.Height -= textHeight + DATAGRIDVIEWRADIOBUTTONCELL_margin;
                    if (radiosBounds.Height >= 0)
                    {
                        this.layout.TotallyDisplayedItemsCount++;
                    }
                    this.layout.DisplayedItemsCount++;
                }
                this.layout.ContentBounds = new Rectangle(this.layout.FirstDisplayedItemLocation, new Size(this.layout.RadioButtonsSize.Width, this.layout.DisplayedItemsCount * (textHeight + DATAGRIDVIEWRADIOBUTTONCELL_margin)));
            }
            else
            {
                this.layout.FirstDisplayedItemLocation = new Point(-1, -1);
                this.layout.ContentBounds = Rectangle.Empty;
            }

            if (this.layout.ScrollingNeeded)
            {
                // Layout / paint the 2 scroll buttons
                var rectArrow = new Rectangle(scrollBounds.Right - this.layout.ScrollButtonsSize.Width,
                                                    scrollBounds.Top,
                                                    this.layout.ScrollButtonsSize.Width,
                                                    this.layout.ScrollButtonsSize.Height);
                this.layout.UpButtonLocation = rectArrow.Location;
                if (paint && DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.ContentBackground))
                {
                    ScrollBarRenderer.DrawArrowButton(graphics, rectArrow, GetScrollBarArrowButtonState(true, mouseOverCell ? mouseLocationCode : DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric, this.layout.FirstDisplayedItemIndex > 0 /*enabled*/));
                }
                rectArrow.Y = scrollBounds.Bottom - this.layout.ScrollButtonsSize.Height;
                this.layout.DownButtonLocation = rectArrow.Location;
                if (paint && DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.ContentBackground))
                {
                    ScrollBarRenderer.DrawArrowButton(graphics, rectArrow, GetScrollBarArrowButtonState(false, mouseOverCell ? mouseLocationCode : DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric, this.layout.FirstDisplayedItemIndex + this.layout.TotallyDisplayedItemsCount < this.Items.Count /*enabled*/));
                }
            }

            // Finally paint the potential error icon
            if (paint &&
                DataGridViewRadioButtonCell.PartPainted(paintParts, DataGridViewPaintParts.ErrorIcon) &&
                !(cellCurrent && this.DataGridView.IsCurrentCellInEditMode) &&
                this.DataGridView.ShowCellErrors)
            {
                PaintErrorIcon(graphics, clipBounds, errorBounds, errorText);
            }
        }
        finally
        {
            backgroundBrush?.Dispose();
        }
    }

    /// <summary>
    /// Raised when the owning grid gets a MouseUp notification
    /// </summary>
    private void DataGridView_MouseUp(object sender, MouseEventArgs e)
    {
        // Unhook the event handler
        this.DataGridView.MouseUp -= new MouseEventHandler(DataGridView_MouseUp);
        this.mouseUpHooked = false;
        // Reset the pressed item index. Since the mouse was released, no item can be pressed anymore.
        this.pressedItemIndex = -1;
    }

    /// <summary>
    /// Raised when the cell's DataSource is initialized.
    /// </summary>
    private void DataSource_Initialized(object sender, EventArgs e)
    {
        Debug.Assert(sender == this.DataSource);
        Debug.Assert(this.DataSource is ISupportInitializeNotification);
        Debug.Assert(this.dataSourceInitializedHookedUp);

        // Unhook the Initialized event.
        if (this.DataSource is ISupportInitializeNotification dsInit)
        {
            dsInit.Initialized -= new EventHandler(DataSource_Initialized);
        }

        // The wait is over: the DataSource is initialized.
        this.dataSourceInitializedHookedUp = false;

        // Check the DisplayMember and ValueMember values - will throw if values don't match existing fields.
        InitializeDisplayMemberPropertyDescriptor(this.DisplayMember);
        InitializeValueMemberPropertyDescriptor(this.ValueMember);
    }

    /// <summary>
    /// Utility function that returns the display value of an item given the
    /// display/value property descriptors and display/value property names.
    /// </summary>
    private object GetItemDisplayValue(object item)
    {
        Debug.Assert(item != null);
        bool displayValueSet = false;
        object displayValue = null;
        if (this.displayMemberProperty != null)
        {
            displayValue = this.displayMemberProperty.GetValue(item);
            displayValueSet = true;
        }
        else if (this.valueMemberProperty != null)
        {
            displayValue = this.valueMemberProperty.GetValue(item);
            displayValueSet = true;
        }
        else if (!string.IsNullOrEmpty(this.DisplayMember))
        {
            var propDesc = TypeDescriptor.GetProperties(item).Find(this.DisplayMember, true /*caseInsensitive*/);
            if (propDesc != null)
            {
                displayValue = propDesc.GetValue(item);
                displayValueSet = true;
            }
        }
        else if (!string.IsNullOrEmpty(this.ValueMember))
        {
            var propDesc = TypeDescriptor.GetProperties(item).Find(this.ValueMember, true /*caseInsensitive*/);
            if (propDesc != null)
            {
                displayValue = propDesc.GetValue(item);
                displayValueSet = true;
            }
        }
        if (!displayValueSet)
        {
            displayValue = item;
        }
        return displayValue;
    }

    /// <summary>
    /// Utility function that returns the value of an item given the
    /// display/value property descriptors and display/value property names.
    /// </summary>
    private object GetItemValue(object item)
    {
        bool valueSet = false;
        object value = null;
        if (this.valueMemberProperty != null)
        {
            value = this.valueMemberProperty.GetValue(item);
            valueSet = true;
        }
        else if (this.displayMemberProperty != null)
        {
            value = this.displayMemberProperty.GetValue(item);
            valueSet = true;
        }
        else if (!string.IsNullOrEmpty(this.ValueMember))
        {
            var propDesc = TypeDescriptor.GetProperties(item).Find(this.ValueMember, true /*caseInsensitive*/);
            if (propDesc != null)
            {
                value = propDesc.GetValue(item);
                valueSet = true;
            }
        }
        if (!valueSet && !string.IsNullOrEmpty(this.DisplayMember))
        {
            var propDesc = TypeDescriptor.GetProperties(item).Find(this.DisplayMember, true /*caseInsensitive*/);
            if (propDesc != null)
            {
                value = propDesc.GetValue(item);
                valueSet = true;
            }
        }
        if (!valueSet)
        {
            value = item;
        }
        return value;
    }

    /// <summary>
    /// Returns the code identifying the part of the cell which is underneath the mouse pointer.
    /// </summary>
    private int GetMouseLocationCode(Graphics graphics, int rowIndex, DataGridViewCellStyle cellStyle, int mouseX, int mouseY)
    {
        // First determine this cell's effective border style.
        bool singleVerticalBorderAdded = !this.DataGridView.RowHeadersVisible && this.DataGridView.AdvancedCellBorderStyle.All == DataGridViewAdvancedCellBorderStyle.Single;
        bool singleHorizontalBorderAdded = !this.DataGridView.ColumnHeadersVisible && this.DataGridView.AdvancedCellBorderStyle.All == DataGridViewAdvancedCellBorderStyle.Single;
        bool isFirstDisplayedColumn = this.ColumnIndex == this.DataGridView.Columns.GetFirstColumn(DataGridViewElementStates.Displayed).Index;
        bool isFirstDisplayedRow = rowIndex == this.DataGridView.Rows.GetFirstRow(DataGridViewElementStates.Displayed);
        DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStylePlaceholder = new(), dataGridViewAdvancedBorderStyleEffective;
        dataGridViewAdvancedBorderStyleEffective = AdjustCellBorderStyle(this.DataGridView.AdvancedCellBorderStyle,
                                                                         dataGridViewAdvancedBorderStylePlaceholder,
                                                                         singleVerticalBorderAdded,
                                                                         singleHorizontalBorderAdded,
                                                                         isFirstDisplayedColumn,
                                                                         isFirstDisplayedRow);
        // Then its size.
        var cellBounds = this.DataGridView.GetCellDisplayRectangle(this.ColumnIndex, rowIndex, false /*cutOverflow*/);
        Debug.Assert(GetSize(rowIndex) == cellBounds.Size);

        // Recompute the layout of the cell.
        ComputeLayout(graphics,
                      cellBounds,
                      cellBounds,
                      rowIndex,
                      DataGridViewElementStates.None,
                      null /*formattedValue*/,
                      null /*errorText*/,
                      cellStyle,
                      dataGridViewAdvancedBorderStyleEffective,
                      DataGridViewPaintParts.None,
                      false /*paint*/);

        // Deduce the cell part beneath the mouse pointer.
        var mousePosition = this.DataGridView.PointToClient(Control.MousePosition);
        Rectangle rect;
        if (this.layout.ScrollingNeeded)
        {
            // Is the mouse over the bottom scroll button?
            rect = new Rectangle(this.layout.DownButtonLocation, this.layout.ScrollButtonsSize);
            if (rect.Contains(mousePosition))
            {
                return DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton;
            }
            // Is the mouse over the upper scroll button?
            rect = new Rectangle(this.layout.UpButtonLocation, this.layout.ScrollButtonsSize);
            if (rect.Contains(mousePosition))
            {
                return DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton;
            }
        }
        if (this.layout.DisplayedItemsCount > 0)
        {
            var radioButtonLocation = this.layout.FirstDisplayedItemLocation;
            int textHeight = cellStyle.Font.Height;
            int itemIndex = this.layout.FirstDisplayedItemIndex;
            var radioButtonBounds = new Rectangle(radioButtonLocation, this.layout.RadioButtonsSize);
            while (itemIndex < this.Items.Count &&
                   itemIndex < this.layout.FirstDisplayedItemIndex + this.maxDisplayedItems &&
                   itemIndex - this.layout.FirstDisplayedItemIndex < this.layout.DisplayedItemsCount)
            {
                if (radioButtonBounds.Contains(mousePosition))
                {
                    // The mouse is over a radio button
                    return itemIndex - this.layout.FirstDisplayedItemIndex;
                }
                itemIndex++;
                radioButtonBounds.Y += textHeight + DATAGRIDVIEWRADIOBUTTONCELL_margin;
            }
        }
        return DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric;
    }

    /// <summary>
    /// Returns a ScrollBarArrowButtonState state given the current mouse location.
    /// </summary>
    private ScrollBarArrowButtonState GetScrollBarArrowButtonState(bool upButton, int mouseLocationCode, bool enabled)
    {
        if (!enabled)
        {
            return upButton ? ScrollBarArrowButtonState.UpDisabled : ScrollBarArrowButtonState.DownDisabled;
        }
        if (mouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationTopScrollButton)
        {
            // Mouse is over upper button
            return Control.MouseButtons == MouseButtons.Left
                ? upButton ? ScrollBarArrowButtonState.UpPressed : ScrollBarArrowButtonState.DownNormal
                : upButton ? ScrollBarArrowButtonState.UpHot : ScrollBarArrowButtonState.DownNormal;
        }
        else if (mouseLocationCode == DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationBottomScrollButton)
        {
            // Mouse is over bottom button
            return Control.MouseButtons == MouseButtons.Left
                ? upButton ? ScrollBarArrowButtonState.UpNormal : ScrollBarArrowButtonState.DownPressed
                : upButton ? ScrollBarArrowButtonState.UpNormal : ScrollBarArrowButtonState.DownHot;
        }
        else
        {
            return upButton ? ScrollBarArrowButtonState.UpNormal : ScrollBarArrowButtonState.DownNormal;
        }
    }

    /// <summary>
    /// Helper function that determines if scrolling buttons should be displayed
    /// </summary>
    private bool GetScrollingNeeded(Graphics graphics, int rowIndex, DataGridViewCellStyle cellStyle, Size contentSize)
    {
        if (this.Items.Count <= 1)
        {
            return false;
        }

        if (this.MaxDisplayedItems >= this.Items.Count &&
            (this.Items.Count * (cellStyle.Font.Height + DATAGRIDVIEWRADIOBUTTONCELL_margin)) + DATAGRIDVIEWRADIOBUTTONCELL_margin <= contentSize.Height /*- borderAndPaddingHeights*/)
        {
            // There is enough vertical room to display all the radio buttons
            return false;
        }

        // Is there enough room to display the scroll buttons?
        var sizeBoxSize = ScrollBarRenderer.GetSizeBoxSize(graphics, ScrollBarState.Normal);
        if ((2 * DATAGRIDVIEWRADIOBUTTONCELL_margin) + sizeBoxSize.Width > contentSize.Width ||
            2 * sizeBoxSize.Height > contentSize.Height)
        {
            // There isn't enough room to show the scroll buttons.
            return false;
        }

        // Scroll buttons are required and there is enough room for them.
        return true;
    }

    /// <summary>
    /// Helper function that sets the displayMemberProperty member based on the DataSource and the provided displayMember field name
    /// </summary>
    private void InitializeDisplayMemberPropertyDescriptor(string displayMember)
    {
        if (this.DataManager != null)
        {
            if (string.IsNullOrEmpty(displayMember))
            {
                this.displayMemberProperty = null;
            }
            else
            {
                var displayBindingMember = new BindingMemberInfo(displayMember);
                // make the DataManager point to the sublist inside this.DataSource
                this.DataManager = this.DataGridView.BindingContext[this.DataSource, displayBindingMember.BindingPath] as CurrencyManager;

                var props = this.DataManager.GetItemProperties();
                var displayMemberProperty = props.Find(displayBindingMember.BindingField, true);
                this.displayMemberProperty = displayMemberProperty ?? throw new ArgumentException("Field called '" + displayMember + "' does not exist.");
            }
        }
    }

    /// <summary>
    /// Helper function that sets the valueMemberProperty member based on the DataSource and the provided valueMember field name
    /// </summary>
    private void InitializeValueMemberPropertyDescriptor(string valueMember)
    {
        if (this.DataManager != null)
        {
            if (string.IsNullOrEmpty(valueMember))
            {
                this.valueMemberProperty = null;
            }
            else
            {
                var valueBindingMember = new BindingMemberInfo(valueMember);
                // make the DataManager point to the sublist inside this.DataSource
                this.DataManager = this.DataGridView.BindingContext[this.DataSource, valueBindingMember.BindingPath] as CurrencyManager;

                var props = this.DataManager.GetItemProperties();
                var valueMemberProperty = props.Find(valueBindingMember.BindingField, true);
                this.valueMemberProperty = valueMemberProperty ?? throw new ArgumentException("Field called '" + valueMember + "' does not exist.");
            }
        }
    }

    /// <summary>
    /// Helper function that invalidates the entire area of an entry
    /// </summary>
    private void InvalidateItem(int itemIndex, int rowIndex)
    {
        if (itemIndex >= this.layout.FirstDisplayedItemIndex &&
            itemIndex < this.layout.FirstDisplayedItemIndex + this.layout.DisplayedItemsCount)
        {
            var cellStyle = GetInheritedStyle(null, rowIndex, false /* includeColors */);
            var radioButtonLocation = this.layout.FirstDisplayedItemLocation;
            int textHeight = cellStyle.Font.Height;
            radioButtonLocation.Y += (textHeight + DATAGRIDVIEWRADIOBUTTONCELL_margin) * (itemIndex - this.layout.FirstDisplayedItemIndex);
            var cellSize = GetSize(rowIndex);
            this.DataGridView.Invalidate(new Rectangle(radioButtonLocation.X, radioButtonLocation.Y, cellSize.Width, System.Math.Max(textHeight + DATAGRIDVIEWRADIOBUTTONCELL_margin, this.layout.RadioButtonsSize.Height)));
        }
    }

    /// <summary>
    /// Helper function that invalidates the glyph section of an entry
    /// </summary>
    private void InvalidateRadioGlyph(int itemIndex, DataGridViewCellStyle cellStyle)
    {
        if (itemIndex >= this.layout.FirstDisplayedItemIndex &&
            itemIndex < this.layout.FirstDisplayedItemIndex + this.layout.DisplayedItemsCount)
        {
            var radioButtonLocation = this.layout.FirstDisplayedItemLocation;
            int textHeight = cellStyle.Font.Height;
            radioButtonLocation.Y += (textHeight + DATAGRIDVIEWRADIOBUTTONCELL_margin) * (itemIndex - this.layout.FirstDisplayedItemIndex);
            this.DataGridView.Invalidate(new Rectangle(radioButtonLocation, this.layout.RadioButtonsSize));
        }
    }

    /// <summary>
    /// Method that declares the cell dirty and notifies the grid of the value change.
    /// </summary>
    private void NotifyDataGridViewOfValueChange()
    {
        this.valueChanged = true;
        Debug.Assert(this.DataGridView != null);
        this.DataGridView.NotifyCurrentCellDirty(true);
    }

    /// <summary>
    /// Paints a single item.
    /// </summary>
    private void PaintItem(
        Graphics graphics,
        Rectangle radiosBounds,
        int rowIndex,
        int itemIndex,
        DataGridViewCellStyle cellStyle,
        bool itemReadOnly,
        bool itemSelected,
        bool mouseOverCell,
        bool paintFocus)
    {
        object itemFormattedValue = GetFormattedValue(GetItemValue(this.Items[itemIndex]),
                                                rowIndex,
                                                ref cellStyle,
                                                null /*valueTypeConverter*/,
                                                null /*formattedValueTypeConverter*/,
                                                DataGridViewDataErrorContexts.Display);
        string itemFormattedText = itemFormattedValue as string;
        if (string.IsNullOrEmpty(itemFormattedText))
        {
            return;
        }
        else
        {
            //Paint the glyph & caption
            var glyphLocation = new Point(radiosBounds.Left + DATAGRIDVIEWRADIOBUTTONCELL_margin, radiosBounds.Top + DATAGRIDVIEWRADIOBUTTONCELL_margin);
            var flags = TextFormatFlags.Top | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPrefix;
            var textBounds = new Rectangle(radiosBounds.Left + (2 * DATAGRIDVIEWRADIOBUTTONCELL_margin) + this.layout.RadioButtonsSize.Width, radiosBounds.Top + DATAGRIDVIEWRADIOBUTTONCELL_margin, radiosBounds.Width - ((2 * DATAGRIDVIEWRADIOBUTTONCELL_margin) + this.layout.RadioButtonsSize.Width), cellStyle.Font.Height + 1 /*radiosBounds.Height - 2 * DATAGRIDVIEWRADIOBUTTONCELL_margin*/);
            int localMouseLocationCode = mouseOverCell ? mouseLocationCode : DATAGRIDVIEWRADIOBUTTONCELL_mouseLocationGeneric;
            using var clipRegion = graphics.Clip;
            graphics.SetClip(radiosBounds);
            var radioButtonState = itemSelected
                ? itemReadOnly
                    ? RadioButtonState.CheckedDisabled
                    : mouseOverCell && this.pressedItemIndex == itemIndex
                        ? localMouseLocationCode + this.layout.FirstDisplayedItemIndex == this.pressedItemIndex
                            ? RadioButtonState.CheckedPressed
                            : RadioButtonState.CheckedHot
                        : localMouseLocationCode + this.layout.FirstDisplayedItemIndex == itemIndex && this.pressedItemIndex == -1
                            ? RadioButtonState.CheckedHot
                            : RadioButtonState.CheckedNormal
                : itemReadOnly
                    ? RadioButtonState.UncheckedDisabled
                    : mouseOverCell && this.pressedItemIndex == itemIndex
                        ? localMouseLocationCode + this.layout.FirstDisplayedItemIndex == this.pressedItemIndex
                            ? RadioButtonState.UncheckedPressed
                            : RadioButtonState.UncheckedHot
                        : localMouseLocationCode + this.layout.FirstDisplayedItemIndex == itemIndex && this.pressedItemIndex == -1
                            ? RadioButtonState.UncheckedHot
                            : RadioButtonState.UncheckedNormal;
            // Note: The cell should only show the focus rectangle when this.DataGridView.ShowFocusCues is true. However that property is
            // protected and can't be accessed directly. A custom grid derived from DataGridView could expose this notion publicly.
            RadioButtonRenderer.DrawRadioButton(graphics,
                                                glyphLocation,
                                                textBounds,
                                                itemFormattedText,
                                                cellStyle.Font,
                                                flags,
                                                paintFocus && /* this.DataGridView.ShowFocusCues && */ this.DataGridView.Focused,
                                                radioButtonState);
            graphics.Clip = clipRegion;
        }
    }

    /// <summary>
    /// Returns true if the provided item successfully became the selected item.
    /// </summary>
    private bool UpdateFormattedValue(int newSelectedItemIndex, int rowIndex)
    {
        if (this.FormattedValueType == null || newSelectedItemIndex == this.selectedItemIndex)
        {
            return false;
        }
        var editingCell = (IDataGridViewEditingCell)this;
        Debug.Assert(newSelectedItemIndex >= 0);
        Debug.Assert(newSelectedItemIndex < this.Items.Count);
        object item = this.Items[newSelectedItemIndex];
        object displayValue = GetItemDisplayValue(item);
        if (this.FormattedValueType.IsAssignableFrom(displayValue.GetType()))
        {
            editingCell.EditingCellFormattedValue = displayValue;
            this.focusedItemIndex = this.selectedItemIndex;
            this.DataGridView.InvalidateCell(this.ColumnIndex, rowIndex);
        }
        return true;
    }
}