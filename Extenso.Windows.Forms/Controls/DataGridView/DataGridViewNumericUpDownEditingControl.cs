//Source: http://msdn2.microsoft.com/en-us/library/aa730881(VS.80).aspx
using System.ComponentModel;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Edits a <see cref="DataGridViewNumericUpDownCell"/> and reports value changes to the owning <see cref="DataGridView"/>.
/// </summary>
[ToolboxItem(false)]
internal class DataGridViewNumericUpDownEditingControl : NumericUpDown, IDataGridViewEditingControl
{
    // The grid that owns this editing control
    private DataGridView dataGridView;

    // Stores the row index in which the editing control resides
    private int rowIndex;

    // Stores whether the editing control's value has changed or not
    private bool valueChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewNumericUpDownEditingControl"/> class that is excluded from the tab order.
    /// </summary>
    public DataGridViewNumericUpDownEditingControl()
    {
        // The editing control must not be part of the tabbing loop
        this.TabStop = false;
    }

    /// <summary>
    /// Gets or sets the <see cref="DataGridView"/> that owns the editing control.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual DataGridView EditingControlDataGridView
    {
        get => this.dataGridView;
        set => this.dataGridView = value;
    }

    // Beginning of the IDataGridViewEditingControl interface implementation
    /// <summary>
    /// Gets or sets the formatted text of the editing control.
    /// </summary>
    /// <remarks>The getter returns the same text as <see cref="GetEditingControlFormattedValue"/>.</remarks>
    /// <exception cref="InvalidCastException">Thrown when the assigned value is not a <see cref="string"/>.</exception>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual object EditingControlFormattedValue
    {
        get => GetEditingControlFormattedValue(DataGridViewDataErrorContexts.Formatting);
        set => this.Text = (string)value;
    }

    /// <summary>
    /// Gets or sets the index of the row that contains the cell being edited.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual int EditingControlRowIndex
    {
        get => this.rowIndex;
        set => this.rowIndex = value;
    }

    /// <summary>
    /// Gets or sets a value indicating whether the edited value has changed.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual bool EditingControlValueChanged
    {
        get => this.valueChanged;
        set => this.valueChanged = value;
    }

    /// <summary>
    /// Gets the cursor shown for the editing panel, which is <see cref="Cursors.Default"/>.
    /// </summary>
    public virtual Cursor EditingPanelCursor => Cursors.Default;

    /// <summary>
    /// Gets a value indicating whether the grid should reposition the control when its value changes. This control returns <see langword="false"/>.
    /// </summary>
    public virtual bool RepositionEditingControlOnValueChange => false;

    /// <summary>
    /// Applies the cell font, colors, and alignment to the editing control.
    /// </summary>
    /// <param name="dataGridViewCellStyle">The style to copy onto the control.</param>
    /// <remarks>
    /// A background color with an alpha below 255 is made opaque and also assigned to the grid's editing panel, because <see cref="NumericUpDown"/> does not paint a transparent background.
    /// Alignment is converted with <see cref="DataGridViewNumericUpDownCell.TranslateAlignment"/>.
    /// </remarks>
    public virtual void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
    {
        this.Font = dataGridViewCellStyle.Font;
        if (dataGridViewCellStyle.BackColor.A < 255)
        {
            // The NumericUpDown control does not support transparent back colors
            var opaqueBackColor = Color.FromArgb(255, dataGridViewCellStyle.BackColor);
            this.BackColor = opaqueBackColor;
            this.dataGridView.EditingPanel.BackColor = opaqueBackColor;
        }
        else
        {
            this.BackColor = dataGridViewCellStyle.BackColor;
        }
        this.ForeColor = dataGridViewCellStyle.ForeColor;
        this.TextAlign = DataGridViewNumericUpDownCell.TranslateAlignment(dataGridViewCellStyle.Alignment);
    }

    /// <summary>
    /// Determines whether the editing control handles the specified key.
    /// </summary>
    /// <param name="keyData">The key that was pressed. Only the key code is examined; modifiers are ignored.</param>
    /// <param name="dataGridViewWantsInputKey"><see langword="true"/> when the grid wants to handle the key; otherwise, <see langword="false"/>.</param>
    /// <returns>
    /// <see langword="true"/> when this control handles the key.
    /// Right and Left are handled unless the caret is already at the edge the key would move past, taking <see cref="Control.RightToLeft"/> into account.
    /// Down is handled while <see cref="NumericUpDown.Value"/> is above <see cref="NumericUpDown.Minimum"/>, and Up is handled while it is below <see cref="NumericUpDown.Maximum"/>.
    /// Home and End are handled unless the entire text is selected.
    /// Delete is handled when the selection is not empty or the caret is not at the end of the text.
    /// For every other key, the result is the opposite of <paramref name="dataGridViewWantsInputKey"/>.
    /// </returns>
    public virtual bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Right:
                {
                    if (this.Controls[1] is TextBox textBox)
                    {
                        // If the end of the selection is at the end of the string,
                        // let the DataGridView treat the key message
                        if ((this.RightToLeft == RightToLeft.No && !(textBox.SelectionLength == 0 && textBox.SelectionStart == textBox.Text.Length)) ||
                            (this.RightToLeft == RightToLeft.Yes && !(textBox.SelectionLength == 0 && textBox.SelectionStart == 0)))
                        {
                            return true;
                        }
                    }
                    break;
                }

            case Keys.Left:
                {
                    if (this.Controls[1] is TextBox textBox)
                    {
                        // If the end of the selection is at the begining of the string
                        // or if the entire text is selected and we did not start editing,
                        // send this character to the dataGridView, else process the key message
                        if ((this.RightToLeft == RightToLeft.No && !(textBox.SelectionLength == 0 && textBox.SelectionStart == 0)) ||
                            (this.RightToLeft == RightToLeft.Yes && !(textBox.SelectionLength == 0 && textBox.SelectionStart == textBox.Text.Length)))
                        {
                            return true;
                        }
                    }
                    break;
                }

            case Keys.Down:
                // If the current value hasn't reached its minimum yet, handle the key. Otherwise let
                // the grid handle it.
                if (this.Value > this.Minimum)
                {
                    return true;
                }
                break;

            case Keys.Up:
                // If the current value hasn't reached its maximum yet, handle the key. Otherwise let
                // the grid handle it.
                if (this.Value < this.Maximum)
                {
                    return true;
                }
                break;

            case Keys.Home:
            case Keys.End:
                {
                    // Let the grid handle the key if the entire text is selected.
                    if (this.Controls[1] is TextBox textBox)
                    {
                        if (textBox.SelectionLength != textBox.Text.Length)
                        {
                            return true;
                        }
                    }
                    break;
                }

            case Keys.Delete:
                {
                    // Let the grid handle the key if the carret is at the end of the text.
                    if (this.Controls[1] is TextBox textBox)
                    {
                        if (textBox.SelectionLength > 0 ||
                            textBox.SelectionStart < textBox.Text.Length)
                        {
                            return true;
                        }
                    }
                    break;
                }
        }
        return !dataGridViewWantsInputKey;
    }

    /// <summary>
    /// Returns the current value formatted with <see cref="NumericUpDown.DecimalPlaces"/> and, when requested, the thousands separator.
    /// </summary>
    /// <param name="context">The formatting context. While the value is read, the control's user-edit flag is set to <see langword="false"/> when <see cref="DataGridViewDataErrorContexts.Display"/> is included and to <see langword="true"/> otherwise, so a paint pass does not push the value to the minimum or maximum.</param>
    /// <returns>The formatted value. The previous user-edit flag is restored before the method returns.</returns>
    public virtual object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
    {
        bool userEdit = this.UserEdit;
        try
        {
            // Prevent the Value from being set to Maximum or Minimum when the cell is being painted.
            this.UserEdit = (context & DataGridViewDataErrorContexts.Display) == 0;
            return this.Value.ToString((this.ThousandsSeparator ? "N" : "F") + this.DecimalPlaces.ToString());
        }
        finally
        {
            this.UserEdit = userEdit;
        }
    }

    /// <summary>
    /// Selects all of the text in the inner text box, or moves the caret to the end of that text.
    /// </summary>
    /// <param name="selectAll"><see langword="true"/> to select all text; <see langword="false"/> to place the caret at the end.</param>
    public virtual void PrepareEditingControlForEdit(bool selectAll)
    {
        if (this.Controls[1] is TextBox textBox)
        {
            if (selectAll)
            {
                textBox.SelectAll();
            }
            else
            {
                // Do not select all the text, but
                // position the caret at the end of the text
                textBox.SelectionStart = textBox.Text.Length;
            }
        }
    }

    /// <summary>
    /// Notifies the grid when a digit, decimal separator, group separator, or negative sign is pressed.
    /// </summary>
    /// <param name="e">The key-press data.</param>
    /// <remarks>Separators are recognized only when the current culture's separator is a single character equal to the key.</remarks>
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);

        // The value changes when a digit, the decimal separator, the group separator or
        // the negative sign is pressed.
        bool notifyValueChange = false;
        if (char.IsDigit(e.KeyChar))
        {
            notifyValueChange = true;
        }
        else
        {
            var numberFormatInfo = System.Globalization.CultureInfo.CurrentCulture.NumberFormat;
            string decimalSeparatorStr = numberFormatInfo.NumberDecimalSeparator;
            string groupSeparatorStr = numberFormatInfo.NumberGroupSeparator;
            string negativeSignStr = numberFormatInfo.NegativeSign;
            if (!string.IsNullOrEmpty(decimalSeparatorStr) && decimalSeparatorStr.Length == 1)
            {
                notifyValueChange = decimalSeparatorStr[0] == e.KeyChar;
            }
            if (!notifyValueChange && !string.IsNullOrEmpty(groupSeparatorStr) && groupSeparatorStr.Length == 1)
            {
                notifyValueChange = groupSeparatorStr[0] == e.KeyChar;
            }
            if (!notifyValueChange && !string.IsNullOrEmpty(negativeSignStr) && negativeSignStr.Length == 1)
            {
                notifyValueChange = negativeSignStr[0] == e.KeyChar;
            }
        }

        if (notifyValueChange)
        {
            // Let the DataGridView know about the value change
            NotifyDataGridViewOfValueChange();
        }
    }

    /// <summary>
    /// Notifies the grid when the value changes while the control has focus.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnValueChanged(EventArgs e)
    {
        base.OnValueChanged(e);
        if (this.Focused)
        {
            // Let the DataGridView know about the value change
            NotifyDataGridViewOfValueChange();
        }
    }

    /// <summary>
    /// Forwards the keyboard message to the inner text box so the first typed character appears there.
    /// </summary>
    /// <param name="m">The window message to forward.</param>
    /// <returns><see langword="true"/> when the inner text box received the message; otherwise, the base result.</returns>
    protected override bool ProcessKeyEventArgs(ref Message m)
    {
        if (this.Controls[1] is TextBox textBox)
        {
            SendMessage(textBox.Handle, m.Msg, m.WParam, m.LParam);
            return true;
        }
        else
        {
            return base.ProcessKeyEventArgs(ref m);
        }
    }

    // Needed to forward keyboard messages to the child TextBox control.
    [System.Runtime.InteropServices.DllImport("USER32.DLL", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    // End of the IDataGridViewEditingControl interface implementation

    /// <summary>
    /// Marks the edited value as changed and notifies the grid once.
    /// </summary>
    private void NotifyDataGridViewOfValueChange()
    {
        if (!this.valueChanged)
        {
            this.valueChanged = true;
            this.dataGridView.NotifyCurrentCellDirty(true);
        }
    }
}