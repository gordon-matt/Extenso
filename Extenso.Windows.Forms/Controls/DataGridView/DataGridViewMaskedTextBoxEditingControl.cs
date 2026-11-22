//---------------------------------------------------------------------
//  This file is part of the Microsoft .NET Framework SDK Code Samples.
//
//  Copyright (C) Microsoft Corporation.  All rights reserved.
//
//This source code is intended only as a supplement to Microsoft
//Development Tools and/or on-line documentation.  See these other
//materials for detailed information regarding Microsoft code samples.
//
//THIS CODE AND INFORMATION ARE PROVIDED AS IS WITHOUT WARRANTY OF ANY
//KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE
//IMPLIED WARRANTIES OF MERCHANTABILITY AND/OR FITNESS FOR A
//PARTICULAR PURPOSE.
//---------------------------------------------------------------------

using System.ComponentModel;

namespace Extenso.Windows.Forms.Controls;

//  Identifies the editing control for the DataGridViewMaskedTextBox column type.  It
//  isn't too much different from a regular DataGridViewMaskedTextBox control,
//  except that it implements the IDataGridViewEditingControl interface.
/// <summary>
/// Edits a masked text box cell and reports changes to the owning <see cref="DataGridView"/>.
/// </summary>
[ToolboxItem(false)]
public class DataGridViewMaskedTextBoxEditingControl : MaskedTextBox, IDataGridViewEditingControl
{
    /// <summary>
    /// Stores the <see cref="DataGridView"/> that owns the editing control.
    /// </summary>
    protected DataGridView dataGridView;

    /// <summary>
    /// Stores the index of the row that contains the cell being edited.
    /// </summary>
    protected int rowIndex;

    /// <summary>
    /// Stores a value indicating whether the edited text has changed.
    /// </summary>
    protected bool valueChanged = false;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewMaskedTextBoxEditingControl"/> class.
    /// </summary>
    public DataGridViewMaskedTextBoxEditingControl()
    {
    }

    //  Notify DataGridView that the value has changed.
    /// <summary>
    /// Marks the edited value as changed and notifies the owning grid that the current cell is dirty.
    /// </summary>
    /// <remarks>No grid is notified when <see cref="dataGridView"/> is <see langword="null"/>.</remarks>
    protected virtual void NotifyDataGridViewOfValueChange()
    {
        this.valueChanged = true;
        this.dataGridView?.NotifyCurrentCellDirty(true);
    }

    /// <summary>
    /// Raises the text-changed event and notifies the owning grid that the edited value changed.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        // Let the DataGridView know about the value change
        NotifyDataGridViewOfValueChange();
    }

    #region IDataGridViewEditingControl Members

    //  Returns or sets the parent DataGridView.
    /// <summary>
    /// Gets or sets the <see cref="DataGridView"/> that owns the editing control.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DataGridView EditingControlDataGridView
    {
        get => this.dataGridView;
        set => this.dataGridView = value;
    }

    //  Sets/Gets the formatted value contents of this cell.
    /// <summary>
    /// Gets or sets the text in the editing control.
    /// </summary>
    /// <remarks>The setter assigns the result of <see cref="object.ToString"/> to <see cref="MaskedTextBox.Text"/> and notifies the grid.</remarks>
    /// <exception cref="NullReferenceException">Thrown when the assigned value is <see langword="null"/>.</exception>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public object EditingControlFormattedValue
    {
        set
        {
            this.Text = value.ToString();
            NotifyDataGridViewOfValueChange();
        }
        get => this.Text;
    }

    //  Indicates the row index of this cell.  This is often -1 for the
    //  template cell, but for other cells, might actually have a value
    //  greater than or equal to zero.
    /// <summary>
    /// Gets or sets the index of the row that contains the cell being edited.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int EditingControlRowIndex
    {
        get => this.rowIndex;
        set => this.rowIndex = value;
    }

    //  Gets or sets our flag indicating whether the value has changed.
    /// <summary>
    /// Gets or sets a value indicating whether the edited text has changed.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool EditingControlValueChanged
    {
        get => valueChanged;
        set => this.valueChanged = value;
    }

    //  Indicates the cursor that should be shown when the user hovers their
    //  mouse over this cell when the editing control is shown.
    /// <summary>
    /// Gets the cursor shown for the editing panel, which is <see cref="Cursors.IBeam"/>.
    /// </summary>
    public Cursor EditingPanelCursor => Cursors.IBeam;

    //  Indicates whether or not the parent DataGridView control should
    //  reposition the editing control every time value change is indicated.
    //  There is no need to do this for the DataGridViewMaskedTextBox.
    /// <summary>
    /// Gets a value indicating whether the grid should reposition the control when its value changes. This control returns <see langword="false"/>.
    /// </summary>
    public bool RepositionEditingControlOnValueChange => false;

    //  Make the DataGridViewMaskedTextBox control match the style and colors of
    //  the host DataGridView control and other editing controls
    //  before showing the editing control.
    /// <summary>
    /// Applies the cell font, background color, and alignment, and sets the foreground color from <see cref="DataGridViewMaskedTextBoxOptions.foreClr"/>.
    /// </summary>
    /// <param name="dataGridViewCellStyle">The style to copy onto the control.</param>
    /// <exception cref="ArgumentException">Thrown when <see cref="DataGridViewCellStyle.Alignment"/> is not a left, center, or right alignment. The exception message is "Error: Invalid Content Alignment!".</exception>
    public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
    {
        this.Font = dataGridViewCellStyle.Font;
        //this.ForeColor = dataGridViewCellStyle.ForeColor;
        //CUSTOM CODE
        this.ForeColor = DataGridViewMaskedTextBoxOptions.foreClr;
        this.BackColor = dataGridViewCellStyle.BackColor;
        this.TextAlign = translateAlignment(dataGridViewCellStyle.Alignment);
    }

    //  Process input key and determine if the key should be used for the editing control
    //  or allowed to be processed by the grid. Handle cursor movement keys for the DataGridViewMaskedTextBox
    //  control; otherwise if the DataGridView doesn't want the input key then let the editing control handle it.
    /// <summary>
    /// Determines whether the editing control handles the specified key.
    /// </summary>
    /// <param name="keyData">The key that was pressed. Only the key code is examined; modifiers are ignored.</param>
    /// <param name="dataGridViewWantsInputKey"><see langword="true"/> when the grid wants to handle the key; otherwise, <see langword="false"/>.</param>
    /// <returns>
    /// <see langword="true"/> when this control handles the key.
    /// Right is handled unless the selection is empty and <see cref="TextBoxBase.SelectionStart"/> equals the length of <see cref="object.ToString"/>.
    /// Left is handled unless the selection is empty and the caret is at position 0.
    /// Home and End are handled unless the selection length equals the length of <see cref="object.ToString"/>.
    /// Page Up and Page Down are handled when <see cref="EditingControlValueChanged"/> is <see langword="true"/>.
    /// Delete is handled when the selection is not empty or the caret is before the length of <see cref="object.ToString"/>.
    /// For every other key, the result is the opposite of <paramref name="dataGridViewWantsInputKey"/>.
    /// </returns>
    public bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Right:
                //
                // If the end of the selection is at the end of the string
                // let the DataGridView treat the key message
                //
                if (!(this.SelectionLength == 0
                      && this.SelectionStart == this.ToString().Length))
                {
                    return true;
                }
                break;

            case Keys.Left:
                //
                // If the end of the selection is at the begining of the
                // string or if the entire text is selected send this character
                // to the dataGridView; else process the key event.
                //
                if (!(this.SelectionLength == 0
                      && this.SelectionStart == 0))
                {
                    return true;
                }
                break;

            case Keys.Home:
            case Keys.End:
                if (this.SelectionLength != this.ToString().Length)
                {
                    return true;
                }
                break;

            case Keys.Prior:
            case Keys.Next:
                if (this.valueChanged)
                {
                    return true;
                }
                break;

            case Keys.Delete:
                if (this.SelectionLength > 0 || this.SelectionStart < this.ToString().Length)
                {
                    return true;
                }
                break;
        }
        //
        // defer to the DataGridView and see if it wants it.
        //
        return !dataGridViewWantsInputKey;
    }

    //   Get the value of the editing control for formatting.
    /// <summary>
    /// Returns the text in the editing control.
    /// </summary>
    /// <param name="context">The formatting context. This value is not used.</param>
    /// <returns>The current <see cref="MaskedTextBox.Text"/>.</returns>
    public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context) => this.Text;

    //  Prepare the editing control for edit.
    /// <summary>
    /// Selects all of the text, or moves the caret to the length of the string returned by <see cref="object.ToString"/>.
    /// </summary>
    /// <param name="selectAll"><see langword="true"/> to select all text; <see langword="false"/> to place the caret at that length.</param>
    public void PrepareEditingControlForEdit(bool selectAll)
    {
        if (selectAll)
        {
            SelectAll();
        }
        else
        {
            //
            // Do not select all the text, but position the caret at the
            // end of the text.
            //
            this.SelectionStart = this.ToString().Length;
        }
    }

    #endregion IDataGridViewEditingControl Members

    /// <summary>
    /// Translates a <see cref="DataGridViewContentAlignment"/> into a <see cref="HorizontalAlignment"/>.
    /// </summary>
    /// <param name="align">The alignment to translate.</param>
    /// <returns>The corresponding horizontal alignment.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="align"/> is not a left, center, or right alignment.</exception>
    private static HorizontalAlignment translateAlignment(DataGridViewContentAlignment align) => align switch
    {
        DataGridViewContentAlignment.TopLeft or DataGridViewContentAlignment.MiddleLeft or DataGridViewContentAlignment.BottomLeft => HorizontalAlignment.Left,
        DataGridViewContentAlignment.TopCenter or DataGridViewContentAlignment.MiddleCenter or DataGridViewContentAlignment.BottomCenter => HorizontalAlignment.Center,
        DataGridViewContentAlignment.TopRight or DataGridViewContentAlignment.MiddleRight or DataGridViewContentAlignment.BottomRight => HorizontalAlignment.Right,
        _ => throw new ArgumentException("Error: Invalid Content Alignment!"),
    };
}
