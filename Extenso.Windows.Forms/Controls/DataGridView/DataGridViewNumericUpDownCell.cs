//Source: http://msdn2.microsoft.com/en-us/library/aa730881(VS.80).aspx
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Displays a <see cref="decimal"/> in a <see cref="DataGridView"/> cell and edits it with a <see cref="NumericUpDown"/>.
/// </summary>
/// <remarks>The formatted text includes <see cref="DecimalPlaces"/> and, when <see cref="ThousandsSeparator"/> is <see langword="true"/>, the current culture's group separator.</remarks>
[DebuggerDisplay("ColumnIndex = {ColumnIndex}, RowIndex = {RowIndex}")]
public class DataGridViewNumericUpDownCell : DataGridViewTextBoxCell
{
    // Default value of the DecimalPlaces property
    internal const int DATAGRIDVIEWNUMERICUPDOWNCELL_defaultDecimalPlaces = 0;

    // Default value of the Increment property
    internal const decimal DATAGRIDVIEWNUMERICUPDOWNCELL_defaultIncrement = decimal.One;

    // Default value of the Maximum property
    internal const decimal DATAGRIDVIEWNUMERICUPDOWNCELL_defaultMaximum = (decimal)100.0;

    // Default value of the Minimum property
    internal const decimal DATAGRIDVIEWNUMERICUPDOWNCELL_defaultMinimum = decimal.Zero;

    // Default value of the ThousandsSeparator property
    internal const bool DATAGRIDVIEWNUMERICUPDOWNCELL_defaultThousandsSeparator = false;

    private const int DATAGRIDVIEWNUMERICUPDOWNCELL_defaultRenderingBitmapHeight = 22;

    // Default dimensions of the static rendering bitmap used for the painting of the non-edited cells
    private const int DATAGRIDVIEWNUMERICUPDOWNCELL_defaultRenderingBitmapWidth = 100;

    private static readonly DataGridViewContentAlignment anyCenter =
        DataGridViewContentAlignment.TopCenter | DataGridViewContentAlignment.MiddleCenter |
        DataGridViewContentAlignment.BottomCenter;

    // Used in TranslateAlignment function
    private static readonly DataGridViewContentAlignment anyRight =
        DataGridViewContentAlignment.TopRight | DataGridViewContentAlignment.MiddleRight |
        DataGridViewContentAlignment.BottomRight;

    // Type of this cell's editing control
    private static readonly Type defaultEditType = typeof(DataGridViewNumericUpDownEditingControl);

    // Type of this cell's value. The formatted value type is string, the same as the base class DataGridViewTextBoxCell
    private static readonly Type defaultValueType = typeof(decimal);

    // The NumericUpDown control used to paint the non-edited cells via a call to NumericUpDown.DrawToBitmap
    [ThreadStatic]
    private static NumericUpDown paintingNumericUpDown;

    // The bitmap used to paint the non-edited cells via a call to NumericUpDown.DrawToBitmap
    [ThreadStatic]
    private static Bitmap renderingBitmap;

    private int decimalPlaces;

    // Caches the value of the DecimalPlaces property
    private decimal increment;

    private decimal maximum;

    // Caches the value of the Increment property
    private decimal minimum;

    // Caches the value of the Minimum property
    // Caches the value of the Maximum property
    private bool thousandsSeparator;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewNumericUpDownCell"/> class with zero decimal places, an increment of 1, a minimum of 0, a maximum of 100, and no thousands separator.
    /// </summary>
    public DataGridViewNumericUpDownCell()
    {
        // Create a thread specific bitmap used for the painting of the non-edited cells
        renderingBitmap ??= new Bitmap(DATAGRIDVIEWNUMERICUPDOWNCELL_defaultRenderingBitmapWidth, DATAGRIDVIEWNUMERICUPDOWNCELL_defaultRenderingBitmapHeight);

        // Create a thread specific NumericUpDown control used for the painting of the non-edited cells
        paintingNumericUpDown ??= new NumericUpDown
        {
            // Some properties only need to be set once for the lifetime of the control:
            BorderStyle = BorderStyle.None,
            Maximum = decimal.MaxValue / 10,
            Minimum = decimal.MinValue / 10
        };

        // Set the default values of the properties:
        this.decimalPlaces = DATAGRIDVIEWNUMERICUPDOWNCELL_defaultDecimalPlaces;
        this.increment = DATAGRIDVIEWNUMERICUPDOWNCELL_defaultIncrement;
        this.minimum = DATAGRIDVIEWNUMERICUPDOWNCELL_defaultMinimum;
        this.maximum = DATAGRIDVIEWNUMERICUPDOWNCELL_defaultMaximum;
        this.thousandsSeparator = DATAGRIDVIEWNUMERICUPDOWNCELL_defaultThousandsSeparator;
    }

    // Caches the value of the ThousandsSeparator property
    /// <summary>
    /// Gets or sets the number of digits shown after the decimal separator.
    /// </summary>
    /// <remarks>The default is 0. Changing the value repaints the cell or, when this instance is a column template, the whole column.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than 0 or greater than 99.</exception>
    [
        DefaultValue(DATAGRIDVIEWNUMERICUPDOWNCELL_defaultDecimalPlaces)
    ]
    public int DecimalPlaces
    {
        get => this.decimalPlaces;

        set
        {
            if (value is < 0 or > 99)
            {
                throw new ArgumentOutOfRangeException("The DecimalPlaces property cannot be smaller than 0 or larger than 99.");
            }
            if (this.decimalPlaces != value)
            {
                SetDecimalPlaces(this.RowIndex, value);
                OnCommonChange();  // Assure that the cell or column gets repainted and autosized if needed
            }
        }
    }

    /// <summary>
    /// Gets the type of the <see cref="NumericUpDown"/> editing control hosted by the cell.
    /// </summary>
    public override Type EditType => defaultEditType; // the type is DataGridViewNumericUpDownEditingControl

    /// <summary>
    /// Gets or sets the amount added or subtracted when the up or down button is clicked.
    /// </summary>
    /// <remarks>The default is 1. Changing the increment does not repaint the cell. The value is also applied to the editing control when this cell owns it.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than 0.</exception>
    public decimal Increment
    {
        get => this.increment;

        set
        {
            if (value < (decimal)0.0)
            {
                throw new ArgumentOutOfRangeException("The Increment property cannot be smaller than 0.");
            }
            SetIncrement(this.RowIndex, value);
            // No call to OnCommonChange is needed since the increment value does not affect the rendering of the cell.
        }
    }

    /// <summary>
    /// Gets or sets the largest value the cell accepts.
    /// </summary>
    /// <remarks>
    /// The default is 100. A current value above the new maximum is clamped, and <see cref="Minimum"/> is lowered when it would otherwise exceed the new maximum.
    /// Changing the value repaints the cell.
    /// </remarks>
    public decimal Maximum
    {
        get => this.maximum;

        set
        {
            if (this.maximum != value)
            {
                SetMaximum(this.RowIndex, value);
                OnCommonChange();
            }
        }
    }

    /// <summary>
    /// Gets or sets the smallest value the cell accepts.
    /// </summary>
    /// <remarks>
    /// The default is 0. A current value below the new minimum is clamped, and <see cref="Maximum"/> is raised when it would otherwise be less than the new minimum.
    /// Changing the value repaints the cell.
    /// </remarks>
    public decimal Minimum
    {
        get => this.minimum;

        set
        {
            if (this.minimum != value)
            {
                SetMinimum(this.RowIndex, value);
                OnCommonChange();
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the formatted value inserts the current culture's thousands separator.
    /// </summary>
    /// <remarks>The default is <see langword="false"/>. Changing the value repaints the cell.</remarks>
    [
        DefaultValue(DATAGRIDVIEWNUMERICUPDOWNCELL_defaultThousandsSeparator)
    ]
    public bool ThousandsSeparator
    {
        get => this.thousandsSeparator;

        set
        {
            if (this.thousandsSeparator != value)
            {
                SetThousandsSeparator(this.RowIndex, value);
                OnCommonChange();
            }
        }
    }

    /// <summary>
    /// Gets or sets the data type of values stored in the cell.
    /// </summary>
    /// <remarks>The getter returns the base value when it is not <see langword="null"/>; otherwise it returns <see cref="decimal"/>.</remarks>
    public override Type ValueType
    {
        get
        {
            var valueType = base.ValueType;
            return valueType ?? defaultValueType;
        }
    }

    /// <summary>
    /// Gets the grid's current editing control when it is a numeric up-down editing control.
    /// </summary>
    private DataGridViewNumericUpDownEditingControl EditingNumericUpDown => this.DataGridView.EditingControl as DataGridViewNumericUpDownEditingControl;

    /// <summary>
    /// Creates a copy of the cell, including <see cref="DecimalPlaces"/>, <see cref="Increment"/>, <see cref="Maximum"/>, <see cref="Minimum"/>, and <see cref="ThousandsSeparator"/>.
    /// </summary>
    /// <returns>The cloned cell.</returns>
    public override object Clone()
    {
        var dataGridViewCell = base.Clone() as DataGridViewNumericUpDownCell;
        if (dataGridViewCell != null)
        {
            dataGridViewCell.DecimalPlaces = this.DecimalPlaces;
            dataGridViewCell.Increment = this.Increment;
            dataGridViewCell.Maximum = this.Maximum;
            dataGridViewCell.Minimum = this.Minimum;
            dataGridViewCell.ThousandsSeparator = this.ThousandsSeparator;
        }
        return dataGridViewCell;
    }

    /// <summary>
    /// Ends the editing session and clears the undo buffer of the editing control's text box.
    /// </summary>
    /// <remarks>Editing controls are reused. Clearing the undo buffer keeps one cell's edits from being undone in the next cell.</remarks>
    /// <exception cref="InvalidOperationException">Thrown when the cell is not attached to a grid or the grid has no editing control. The exception message is "Cell is detached or its grid has no editing control."</exception>
    [
        EditorBrowsable(EditorBrowsableState.Advanced)
    ]
    public override void DetachEditingControl()
    {
        var dataGridView = this.DataGridView;
        if (dataGridView == null || dataGridView.EditingControl == null)
        {
            throw new InvalidOperationException("Cell is detached or its grid has no editing control.");
        }

        if (dataGridView.EditingControl is NumericUpDown numericUpDown)
        {
            // Editing controls get recycled. Indeed, when a DataGridViewNumericUpDownCell cell gets edited
            // after another DataGridViewNumericUpDownCell cell, the same editing control gets reused for
            // performance reasons (to avoid an unnecessary control destruction and creation).
            // Here the undo buffer of the TextBox inside the NumericUpDown control gets cleared to avoid
            // interferences between the editing sessions.
            var textBox = numericUpDown.Controls[1] as TextBox;
            textBox?.ClearUndo();
        }

        base.DetachEditingControl();
    }

    /// <summary>
    /// Copies <see cref="DecimalPlaces"/>, <see cref="Increment"/>, <see cref="Maximum"/>, <see cref="Minimum"/>, and <see cref="ThousandsSeparator"/> onto the editing control and assigns its text.
    /// </summary>
    /// <param name="rowIndex">The index of the row being edited.</param>
    /// <param name="initialFormattedValue">The formatted value supplied by the grid. A <see cref="string"/> value is assigned to the editing control; any other value clears its text.</param>
    /// <param name="dataGridViewCellStyle">The style passed to the base implementation.</param>
    public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
    {
        base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
        if (this.DataGridView.EditingControl is NumericUpDown numericUpDown)
        {
            numericUpDown.BorderStyle = BorderStyle.None;
            numericUpDown.DecimalPlaces = this.DecimalPlaces;
            numericUpDown.Increment = this.Increment;
            numericUpDown.Maximum = this.Maximum;
            numericUpDown.Minimum = this.Minimum;
            numericUpDown.ThousandsSeparator = this.ThousandsSeparator;
            numericUpDown.Text = initialFormattedValue is not string initialFormattedValueStr ? string.Empty : initialFormattedValueStr;
        }
    }

    /// <summary>
    /// Determines whether the key starts editing. A digit, a numpad digit, the current culture's negative sign, or the subtract key starts editing when no modifier is pressed.
    /// </summary>
    /// <param name="e">The key data.</param>
    /// <returns><see langword="true"/> when the key should start editing; otherwise, <see langword="false"/>.</returns>
    public override bool KeyEntersEditMode(KeyEventArgs e)
    {
        var numberFormatInfo = CultureInfo.CurrentCulture.NumberFormat;
        var negativeSignKey = Keys.None;
        string negativeSignStr = numberFormatInfo.NegativeSign;
        if (!string.IsNullOrEmpty(negativeSignStr) && negativeSignStr.Length == 1)
        {
            negativeSignKey = (Keys)VkKeyScan(negativeSignStr[0]);
        }

        return (char.IsDigit((char)e.KeyCode) ||
             (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9) ||
             negativeSignKey == e.KeyCode ||
             Keys.Subtract == e.KeyCode) &&
            !e.Shift && !e.Alt && !e.Control;
    }

    /// <summary>
    /// Positions the editing control inside the cell, inset by one pixel on each side and aligned to <paramref name="cellStyle"/>.
    /// </summary>
    /// <param name="setLocation">Passed to the base positioning calculation. This override then assigns the control's location from the adjusted bounds.</param>
    /// <param name="setSize">Passed to the base positioning calculation. This override then assigns the control's size from the adjusted bounds.</param>
    /// <param name="cellBounds">The bounds of the cell.</param>
    /// <param name="cellClip">The visible portion of the cell.</param>
    /// <param name="cellStyle">The style whose alignment and font determine the vertical placement.</param>
    /// <param name="singleVerticalBorderAdded"><see langword="true"/> when an extra vertical border was added to the cell.</param>
    /// <param name="singleHorizontalBorderAdded"><see langword="true"/> when an extra horizontal border was added to the cell.</param>
    /// <param name="isFirstDisplayedColumn"><see langword="true"/> when the cell is in the first displayed column.</param>
    /// <param name="isFirstDisplayedRow"><see langword="true"/> when the cell is in the first displayed row.</param>
    public override void PositionEditingControl(bool setLocation, bool setSize,
        Rectangle cellBounds, Rectangle cellClip, DataGridViewCellStyle cellStyle,
        bool singleVerticalBorderAdded, bool singleHorizontalBorderAdded,
        bool isFirstDisplayedColumn, bool isFirstDisplayedRow)
    {
        var editingControlBounds = PositionEditingPanel(
            cellBounds,
            cellClip,
            cellStyle,
            singleVerticalBorderAdded,
            singleHorizontalBorderAdded,
            isFirstDisplayedColumn,
            isFirstDisplayedRow);

        editingControlBounds = GetAdjustedEditingControlBounds(editingControlBounds, cellStyle);
        this.DataGridView.EditingControl.Location = new Point(editingControlBounds.X, editingControlBounds.Y);
        this.DataGridView.EditingControl.Size = new Size(editingControlBounds.Width, editingControlBounds.Height);
    }

    /// <summary>
    /// Converts a <see cref="DataGridViewContentAlignment"/> into a <see cref="HorizontalAlignment"/>.
    /// </summary>
    /// <param name="align">The alignment to convert.</param>
    /// <returns><see cref="HorizontalAlignment.Right"/> or <see cref="HorizontalAlignment.Center"/> when those bits are set; otherwise, <see cref="HorizontalAlignment.Left"/>.</returns>
    internal static HorizontalAlignment TranslateAlignment(DataGridViewContentAlignment align) => (align & anyRight) != 0
            ? HorizontalAlignment.Right
            : (align & anyCenter) != 0 ? HorizontalAlignment.Center : HorizontalAlignment.Left;

    /// <summary>
    /// Sets <see cref="DecimalPlaces"/> without repainting the cell.
    /// </summary>
    /// <param name="rowIndex">The row that owns the editing control, or -1 when this cell is shared or is a template. The editing control is updated only when this cell owns it for that row.</param>
    /// <param name="value">The number of decimal places. The caller must supply a value from 0 through 99.</param>
    internal void SetDecimalPlaces(int rowIndex, int value)
    {
        Debug.Assert(value is >= 0 and <= 99);
        this.decimalPlaces = value;
        if (OwnsEditingNumericUpDown(rowIndex))
        {
            this.EditingNumericUpDown.DecimalPlaces = value;
        }
    }

    /// <summary>
    /// Sets <see cref="Increment"/> without repainting the cell.
    /// </summary>
    /// <param name="rowIndex">The row that owns the editing control, or -1 when this cell is shared or is a template. The editing control is updated only when this cell owns it for that row.</param>
    /// <param name="value">The increment. The caller must supply a value greater than or equal to 0.</param>
    internal void SetIncrement(int rowIndex, decimal value)
    {
        Debug.Assert(value >= (decimal)0.0);
        this.increment = value;
        if (OwnsEditingNumericUpDown(rowIndex))
        {
            this.EditingNumericUpDown.Increment = value;
        }
    }

    /// <summary>
    /// Sets <see cref="Maximum"/>, lowers <see cref="Minimum"/> when required, and clamps the current cell value.
    /// </summary>
    /// <param name="rowIndex">The row whose value is clamped, or -1 when this cell is shared or is a template.</param>
    /// <param name="value">The new maximum.</param>
    internal void SetMaximum(int rowIndex, decimal value)
    {
        this.maximum = value;
        if (this.minimum > this.maximum)
        {
            this.minimum = this.maximum;
        }
        object cellValue = GetValue(rowIndex);
        if (cellValue != null)
        {
            decimal currentValue = Convert.ToDecimal(cellValue);
            decimal constrainedValue = Constrain(currentValue);
            if (constrainedValue != currentValue)
            {
                SetValue(rowIndex, constrainedValue);
            }
        }
        Debug.Assert(this.maximum == value);
        if (OwnsEditingNumericUpDown(rowIndex))
        {
            this.EditingNumericUpDown.Maximum = value;
        }
    }

    /// <summary>
    /// Sets <see cref="Minimum"/>, raises <see cref="Maximum"/> when required, and clamps the current cell value.
    /// </summary>
    /// <param name="rowIndex">The row whose value is clamped, or -1 when this cell is shared or is a template.</param>
    /// <param name="value">The new minimum.</param>
    internal void SetMinimum(int rowIndex, decimal value)
    {
        this.minimum = value;
        if (this.minimum > this.maximum)
        {
            this.maximum = value;
        }
        object cellValue = GetValue(rowIndex);
        if (cellValue != null)
        {
            decimal currentValue = Convert.ToDecimal(cellValue);
            decimal constrainedValue = Constrain(currentValue);
            if (constrainedValue != currentValue)
            {
                SetValue(rowIndex, constrainedValue);
            }
        }
        Debug.Assert(this.minimum == value);
        if (OwnsEditingNumericUpDown(rowIndex))
        {
            this.EditingNumericUpDown.Minimum = value;
        }
    }

    /// <summary>
    /// Sets <see cref="ThousandsSeparator"/> without repainting the cell.
    /// </summary>
    /// <param name="rowIndex">The row that owns the editing control, or -1 when this cell is shared or is a template. The editing control is updated only when this cell owns it for that row.</param>
    /// <param name="value"><see langword="true"/> to insert the thousands separator; otherwise, <see langword="false"/>.</param>
    internal void SetThousandsSeparator(int rowIndex, bool value)
    {
        this.thousandsSeparator = value;
        if (OwnsEditingNumericUpDown(rowIndex))
        {
            this.EditingNumericUpDown.ThousandsSeparator = value;
        }
    }

    /// <summary>
    /// Returns the error-icon bounds shifted 16 pixels away from the up-down buttons.
    /// </summary>
    /// <param name="graphics">The graphics context passed to the base implementation.</param>
    /// <param name="cellStyle">The style passed to the base implementation.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <returns>The base bounds moved right when the grid is right-to-left, and left otherwise.</returns>
    protected override Rectangle GetErrorIconBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
    {
        const int ButtonsWidth = 16;

        var errorIconBounds = base.GetErrorIconBounds(graphics, cellStyle, rowIndex);
        errorIconBounds.X = this.DataGridView.RightToLeft == RightToLeft.Yes ? errorIconBounds.Left + ButtonsWidth : errorIconBounds.Left - ButtonsWidth;
        return errorIconBounds;
    }

    /// <summary>
    /// Formats the cell value with <see cref="DecimalPlaces"/> and, when requested, the thousands separator.
    /// </summary>
    /// <param name="value">The raw cell value.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <param name="cellStyle">The style passed to the base implementation. The base method may replace it.</param>
    /// <param name="valueTypeConverter">The converter passed to the base implementation.</param>
    /// <param name="formattedValueTypeConverter">The formatted-value converter passed to the base implementation.</param>
    /// <param name="context">The reason the grid is formatting the value.</param>
    /// <returns>
    /// The number formatted with the <c>N</c> standard format when <see cref="ThousandsSeparator"/> is <see langword="true"/>, or the <c>F</c> format otherwise, using <see cref="DecimalPlaces"/> digits,
    /// when the base formatting only performed the default decimal-to-string conversion. Otherwise, the base formatted value is returned unchanged.
    /// </returns>
    protected override object GetFormattedValue(object value, int rowIndex,
        ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter,
        TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context)
    {
        // By default, the base implementation converts the decimal 1234.5 into the string "1234.5"
        object formattedValue = base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);
        string formattedNumber = formattedValue as string;
        if (!string.IsNullOrEmpty(formattedNumber) && value != null)
        {
            decimal unformattedDecimal = Convert.ToDecimal(value);
            decimal formattedDecimal = Convert.ToDecimal(formattedNumber);
            if (unformattedDecimal == formattedDecimal)
            {
                // The base implementation of GetFormattedValue (which triggers the CellFormatting event) did nothing else than
                // the typical 1234.5 to "1234.5" conversion. But depending on the values of ThousandsSeparator and DecimalPlaces,
                // this may not be the actual string displayed. The real formatted value may be "1,234.500"
                return formattedDecimal.ToString((this.ThousandsSeparator ? "N" : "F") + this.DecimalPlaces.ToString());
            }
        }
        return formattedValue;
    }

    /// <summary>
    /// Returns the base preferred size plus 24 pixels of width for the up-down buttons when the width constraint is 0.
    /// </summary>
    /// <param name="graphics">The graphics context passed to the base implementation.</param>
    /// <param name="cellStyle">The style passed to the base implementation.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <param name="constraintSize">The maximum size allotted for the cell. Extra button width is added only when <see cref="Size.Width"/> is 0.</param>
    /// <returns>The preferred size, or a size of (-1, -1) when the cell is not attached to a grid.</returns>
    protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
    {
        if (this.DataGridView == null)
        {
            return new Size(-1, -1);
        }

        var preferredSize = base.GetPreferredSize(graphics, cellStyle, rowIndex, constraintSize);
        if (constraintSize.Width == 0)
        {
            const int ButtonsWidth = 16; // Account for the width of the up/down buttons.
            const int ButtonMargin = 8;  // Account for some blank pixels between the text and buttons.
            preferredSize.Width += ButtonsWidth + ButtonMargin;
        }
        return preferredSize;
    }

    /// <summary>
    /// Paints the cell borders and background, then paints a <see cref="NumericUpDown"/> into the content area when the cell is not being edited.
    /// </summary>
    /// <param name="graphics">The graphics surface to draw on.</param>
    /// <param name="clipBounds">The clipping rectangle.</param>
    /// <param name="cellBounds">The bounds of the cell.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <param name="cellState">The state of the cell. The selected state selects the selection background color.</param>
    /// <param name="value">The raw cell value passed to the base implementation.</param>
    /// <param name="formattedValue">The text shown in the painted numeric control.</param>
    /// <param name="errorText">The error text. The error icon is painted after the numeric control.</param>
    /// <param name="cellStyle">The style applied to the painted numeric control.</param>
    /// <param name="advancedBorderStyle">The border style of the cell.</param>
    /// <param name="paintParts">The parts of the cell that the grid asked to paint.</param>
    /// <remarks>
    /// The base call omits the error icon and content foreground. A transparent background color is made opaque because <see cref="NumericUpDown"/> does not paint a transparent background.
    /// The method returns without drawing when the cell is not attached to a grid, and it skips the numeric control while the cell is being edited.
    /// </remarks>
    protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds,
        int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue,
        string errorText, DataGridViewCellStyle cellStyle,
        DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
    {
        if (this.DataGridView == null)
        {
            return;
        }

        // First paint the borders and background of the cell.
        base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle,
                   paintParts & ~(DataGridViewPaintParts.ErrorIcon | DataGridViewPaintParts.ContentForeground));

        var ptCurrentCell = this.DataGridView.CurrentCellAddress;
        bool cellCurrent = ptCurrentCell.X == this.ColumnIndex && ptCurrentCell.Y == rowIndex;
        bool cellEdited = cellCurrent && this.DataGridView.EditingControl != null;

        // If the cell is in editing mode, there is nothing else to paint
        if (!cellEdited)
        {
            if (PartPainted(paintParts, DataGridViewPaintParts.ContentForeground))
            {
                // Paint a NumericUpDown control
                // Take the borders into account
                var borderWidths = BorderWidths(advancedBorderStyle);
                var valBounds = cellBounds;
                valBounds.Offset(borderWidths.X, borderWidths.Y);
                valBounds.Width -= borderWidths.Right;
                valBounds.Height -= borderWidths.Bottom;
                // Also take the padding into account
                if (cellStyle.Padding != Padding.Empty)
                {
                    if (this.DataGridView.RightToLeft == RightToLeft.Yes)
                    {
                        valBounds.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
                    }
                    else
                    {
                        valBounds.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
                    }
                    valBounds.Width -= cellStyle.Padding.Horizontal;
                    valBounds.Height -= cellStyle.Padding.Vertical;
                }
                // Determine the NumericUpDown control location
                valBounds = GetAdjustedEditingControlBounds(valBounds, cellStyle);

                bool cellSelected = (cellState & DataGridViewElementStates.Selected) != 0;

                if (renderingBitmap.Width < valBounds.Width ||
                    renderingBitmap.Height < valBounds.Height)
                {
                    // The static bitmap is too small, a bigger one needs to be allocated.
                    renderingBitmap.Dispose();
                    renderingBitmap = new Bitmap(valBounds.Width, valBounds.Height);
                }
                // Make sure the NumericUpDown control is parented to a visible control
                if (paintingNumericUpDown.Parent == null || !paintingNumericUpDown.Parent.Visible)
                {
                    paintingNumericUpDown.Parent = this.DataGridView;
                }
                // Set all the relevant properties
                paintingNumericUpDown.TextAlign = DataGridViewNumericUpDownCell.TranslateAlignment(cellStyle.Alignment);
                paintingNumericUpDown.DecimalPlaces = this.DecimalPlaces;
                paintingNumericUpDown.ThousandsSeparator = this.ThousandsSeparator;
                paintingNumericUpDown.Font = cellStyle.Font;
                paintingNumericUpDown.Width = valBounds.Width;
                paintingNumericUpDown.Height = valBounds.Height;
                paintingNumericUpDown.RightToLeft = this.DataGridView.RightToLeft;
                paintingNumericUpDown.Location = new Point(0, -paintingNumericUpDown.Height - 100);
                paintingNumericUpDown.Text = formattedValue as string;

                var backColor = PartPainted(paintParts, DataGridViewPaintParts.SelectionBackground) && cellSelected
                    ? cellStyle.SelectionBackColor
                    : cellStyle.BackColor;
                if (PartPainted(paintParts, DataGridViewPaintParts.Background))
                {
                    if (backColor.A < 255)
                    {
                        // The NumericUpDown control does not support transparent back colors
                        backColor = Color.FromArgb(255, backColor);
                    }
                    paintingNumericUpDown.BackColor = backColor;
                }
                // Finally paint the NumericUpDown control
                var srcRect = new Rectangle(0, 0, valBounds.Width, valBounds.Height);
                if (srcRect.Width > 0 && srcRect.Height > 0)
                {
                    paintingNumericUpDown.DrawToBitmap(renderingBitmap, srcRect);
                    graphics.DrawImage(renderingBitmap, new Rectangle(valBounds.Location, valBounds.Size),
                                       srcRect, GraphicsUnit.Pixel);
                }
            }
            if (PartPainted(paintParts, DataGridViewPaintParts.ErrorIcon))
            {
                // Paint the potential error icon on top of the NumericUpDown control
                base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText,
                           cellStyle, advancedBorderStyle, DataGridViewPaintParts.ErrorIcon);
            }
        }
    }

    /// <summary>
    /// Little utility function called by the Paint function to see if a particular part needs to be painted.
    /// </summary>
    private static bool PartPainted(DataGridViewPaintParts paintParts, DataGridViewPaintParts paintPart) => (paintParts & paintPart) != 0;

    // Used in KeyEntersEditMode function
    [System.Runtime.InteropServices.DllImport("USER32.DLL", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
    private static extern short VkKeyScan(char key);

    /// <summary>
    /// Returns the provided value constrained to be within the min and max.
    /// </summary>
    private decimal Constrain(decimal value)
    {
        Debug.Assert(this.minimum <= this.maximum);
        if (value < this.minimum)
        {
            value = this.minimum;
        }
        if (value > this.maximum)
        {
            value = this.maximum;
        }
        return value;
    }

    /// <summary>
    /// Adjusts the location and size of the editing control given the alignment characteristics of the cell
    /// </summary>
    private Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle)
    {
        // Add a 1 pixel padding on the left and right of the editing control
        editingControlBounds.X += 1;
        editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 2);

        // Adjust the vertical location of the editing control:
        int preferredHeight = cellStyle.Font.Height + 3;
        if (preferredHeight < editingControlBounds.Height)
        {
            switch (cellStyle.Alignment)
            {
                case DataGridViewContentAlignment.MiddleLeft:
                case DataGridViewContentAlignment.MiddleCenter:
                case DataGridViewContentAlignment.MiddleRight:
                    editingControlBounds.Y += (editingControlBounds.Height - preferredHeight) / 2;
                    break;

                case DataGridViewContentAlignment.BottomLeft:
                case DataGridViewContentAlignment.BottomCenter:
                case DataGridViewContentAlignment.BottomRight:
                    editingControlBounds.Y += editingControlBounds.Height - preferredHeight;
                    break;
            }
        }

        return editingControlBounds;
    }

    /// <summary>
    /// Called when a cell characteristic that affects its rendering and/or preferred size has changed.
    /// This implementation only takes care of repainting the cells. The DataGridView's autosizing methods
    /// also need to be called in cases where some grid elements autosize.
    /// </summary>
    private void OnCommonChange()
    {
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

    /// <summary>
    /// Determines whether this cell, at the given row index, shows the grid's editing control or not.
    /// The row index needs to be provided as a parameter because this cell may be shared among multiple rows.
    /// </summary>
    private bool OwnsEditingNumericUpDown(int rowIndex) =>
        rowIndex != -1 &&
        this.DataGridView != null &&
        this.DataGridView.EditingControl is DataGridViewNumericUpDownEditingControl numericUpDownEditingControl &&
        rowIndex == ((IDataGridViewEditingControl)numericUpDownEditingControl).EditingControlRowIndex;
}