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

//  The base object for the custom column type.  Programmers manipulate
//  the column types most often when working with the DataGridView, and
//  this one sets the basics and Cell Template values controlling the
//  default behaviour for cells of this column type.
/// <summary>
/// Hosts masked text box cells in a <see cref="DataGridView"/>.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Mask"/>, <see cref="PromptChar"/>, <see cref="IncludeLiterals"/>, <see cref="IncludePrompt"/>, and <see cref="ValidatingType"/> are stored on the column and copied to the template cell.
/// When the column belongs to a grid, each setter also copies the new value to <c>Rows[i].Cells[i]</c> when that cell is a masked text box cell. The column index is not used.
/// </para>
/// <para>
/// While editing, the mask comes from the cell when the cell mask is not empty and otherwise from <see cref="Mask"/>.
/// The prompt character and validating type come from the cell.
/// <see cref="IncludeLiterals"/> and <see cref="IncludePrompt"/> are not assigned to the editing control.
/// </para>
/// </remarks>
public class DataGridViewMaskedTextBoxColumn : DataGridViewColumn
{
    //CUSTOM CODE
    private Color foreColor;

    private bool includeLiterals;
    private bool includePrompt;
    private string mask;
    private char promptChar;
    private Type validatingType;

    //  Initializes a new instance of this class, making sure to pass
    //  to its base constructor an instance of a DataGridViewMaskedTextBoxCell
    //  class to use as the basic template.
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewMaskedTextBoxColumn"/> class whose template is a masked text box cell.
    /// </summary>
    public DataGridViewMaskedTextBoxColumn() : base(new DataGridViewMaskedTextBoxCell())
    {
    }

    //  The template cell that will be used for this column by default,
    //  unless a specific cell is set for a particular row.
    //
    //  A DataGridViewMaskedTextBoxCell cell which will serve as the template cell
    //  for this column.
    /// <summary>
    /// Gets or sets the template used to create cells for the column.
    /// </summary>
    /// <exception cref="InvalidCastException">
    /// Thrown when the assigned value is not <see langword="null"/> and a <see cref="DataGridViewMaskedTextBoxCell"/> is not assignment-compatible with that value's runtime type.
    /// The exception message is "Cell type is not based upon the DataGridViewMaskedTextBoxCell."
    /// </exception>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override DataGridViewCell CellTemplate
    {
        get => base.CellTemplate;
        set
        {
            //  Only cell types that derive from DataGridViewMaskedTextBoxCell are supported as the cell template.
            if (value != null && !value.GetType().IsAssignableFrom(typeof(DataGridViewMaskedTextBoxCell)))
            {
                string s = "Cell type is not based upon the DataGridViewMaskedTextBoxCell.";//CustomColumnMain.GetResourceManager().GetString("excNotDataGridViewMaskedTextBox");
                throw new InvalidCastException(s);
            }

            base.CellTemplate = value;
        }
    }

    /// <summary>
    /// Gets or sets the foreground color stored for masked editing controls.
    /// </summary>
    /// <remarks>
    /// The setter also assigns <see cref="DataGridViewMaskedTextBoxOptions.foreClr"/>.
    /// The editing control applies that shared color instead of the cell style's foreground color.
    /// </remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ForeColor
    {
        get => foreColor;
        set
        {
            foreColor = value;
            DataGridViewMaskedTextBoxOptions.foreClr = foreColor;
        }
    }

    //  Controls whether or not literal (non-prompt) characters should
    //  be included in the output of the Text property for newly entered
    //  data in a cell of this type.
    //
    //  See the DataGridViewMaskedTextBox control documentation for more details.
    /// <summary>
    /// Gets or sets a value indicating whether literal mask characters are recorded on the column and its cells.
    /// </summary>
    /// <remarks>The value is copied as described on the class. The editing control does not read it when editing begins.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual bool IncludeLiterals
    {
        get => this.includeLiterals;
        set
        {
            DataGridViewMaskedTextBoxCell mtbc;
            DataGridViewCell dgvc;
            int rowCount;

            if (this.includeLiterals != value)
            {
                this.includeLiterals = value;
                //
                // first, update the value on the template cell.
                //
                mtbc = (DataGridViewMaskedTextBoxCell)this.CellTemplate;
                mtbc.IncludeLiterals = TriBool(value);
                //
                // now set it on all cells in other rows as well.
                //
                if (this.DataGridView != null && this.DataGridView.Rows != null)
                {
                    rowCount = this.DataGridView.Rows.Count;
                    for (int x = 0; x < rowCount; x++)
                    {
                        dgvc = this.DataGridView.Rows.SharedRow(x).Cells[x];
                        if (dgvc is DataGridViewMaskedTextBoxCell)
                        {
                            mtbc = (DataGridViewMaskedTextBoxCell)dgvc;
                            mtbc.IncludeLiterals = TriBool(value);
                        }
                    }
                }
            }
        }
    }

    //   Indicates whether any unfilled characters in the mask should be
    //   be included as prompt characters when somebody asks for the text
    //   of the DataGridViewMaskedTextBox for a particular cell programmatically.
    //
    //   See the DataGridViewMaskedTextBox control documentation for more details.
    /// <summary>
    /// Gets or sets a value indicating whether prompt characters are recorded on the column and its cells.
    /// </summary>
    /// <remarks>The value is copied as described on the class. The editing control does not read it when editing begins.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual bool IncludePrompt
    {
        get => this.includePrompt;
        set
        {
            DataGridViewMaskedTextBoxCell mtbc;
            DataGridViewCell dgvc;
            int rowCount;

            if (this.includePrompt != value)
            {
                this.includePrompt = value;

                //
                // first, update the value on the template cell.
                //
                mtbc = (DataGridViewMaskedTextBoxCell)this.CellTemplate;
                mtbc.IncludePrompt = TriBool(value);

                //
                // now set it on all cells in other rows as well.
                //
                if (this.DataGridView != null && this.DataGridView.Rows != null)
                {
                    rowCount = this.DataGridView.Rows.Count;
                    for (int x = 0; x < rowCount; x++)
                    {
                        dgvc = this.DataGridView.Rows.SharedRow(x).Cells[x];
                        if (dgvc is DataGridViewMaskedTextBoxCell)
                        {
                            mtbc = (DataGridViewMaskedTextBoxCell)dgvc;
                            mtbc.IncludePrompt = TriBool(value);
                        }
                    }
                }
            }
        }
    }

    //  Indicates the Mask property that is used on the DataGridViewMaskedTextBox
    //  for entering new data into cells of this type.
    //
    //  See the DataGridViewMaskedTextBox control documentation for more details.
    /// <summary>
    /// Gets or sets the mask used by the editing control when the cell's own mask is empty.
    /// </summary>
    /// <remarks>The setter also copies the mask onto the template cell and the diagonal cells described on the class.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual string Mask
    {
        get => this.mask;
        set
        {
            DataGridViewMaskedTextBoxCell mtbc;
            DataGridViewCell dgvc;
            int rowCount;

            if (this.mask != value)
            {
                this.mask = value;
                //
                // first, update the value on the template cell.
                //
                mtbc = (DataGridViewMaskedTextBoxCell)this.CellTemplate;
                mtbc.Mask = value;

                //
                // now set it on all cells in other rows as well.
                //
                if (this.DataGridView != null && this.DataGridView.Rows != null)
                {
                    rowCount = this.DataGridView.Rows.Count;
                    for (int x = 0; x < rowCount; x++)
                    {
                        dgvc = this.DataGridView.Rows.SharedRow(x).Cells[x];
                        if (dgvc is DataGridViewMaskedTextBoxCell)
                        {
                            mtbc = (DataGridViewMaskedTextBoxCell)dgvc;
                            mtbc.Mask = value;
                        }
                    }
                }
            }
        }
    }

    //  By default, the DataGridViewMaskedTextBox uses the underscore (_) character
    //  to prompt for required characters.  This propertly lets you
    //  choose a different one.
    //
    //  See the DataGridViewMaskedTextBox control documentation for more details.
    /// <summary>
    /// Gets or sets the prompt character copied onto the template cell and the diagonal cells described on the class.
    /// </summary>
    /// <remarks>The editing control uses the cell's prompt character. A cell that has not been updated keeps the default underscore.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual char PromptChar
    {
        get => this.promptChar;
        set
        {
            DataGridViewMaskedTextBoxCell mtbc;
            DataGridViewCell dgvc;
            int rowCount;

            if (this.promptChar != value)
            {
                this.promptChar = value;
                //
                // first, update the value on the template cell.
                //
                mtbc = (DataGridViewMaskedTextBoxCell)this.CellTemplate;
                mtbc.PromptChar = value;
                //
                // now set it on all cells in other rows as well.
                //
                if (this.DataGridView != null && this.DataGridView.Rows != null)
                {
                    rowCount = this.DataGridView.Rows.Count;
                    for (int x = 0; x < rowCount; x++)
                    {
                        dgvc = this.DataGridView.Rows.SharedRow(x).Cells[x];
                        if (dgvc is DataGridViewMaskedTextBoxCell)
                        {
                            mtbc = (DataGridViewMaskedTextBoxCell)dgvc;
                            mtbc.PromptChar = value;
                        }
                    }
                }
            }
        }
    }

    //  Indicates the type against any data entered in the DataGridViewMaskedTextBox
    //  should be validated.  The DataGridViewMaskedTextBox control will attempt to
    //  instantiate this type and assign the value from the contents of
    //  the text box.  An error will occur if it fails to assign to this
    //  type.
    //
    //  See the DataGridViewMaskedTextBox control documentation for more details.
    /// <summary>
    /// Gets or sets the validating type copied onto the template cell and the diagonal cells described on the class.
    /// </summary>
    /// <remarks>The editing control uses the cell's validating type. A new cell defaults that type to <see cref="string"/>, so this property affects editing only after the cell has been updated.</remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public virtual Type ValidatingType
    {
        get => this.validatingType;
        set
        {
            DataGridViewMaskedTextBoxCell mtbc;
            DataGridViewCell dgvc;
            int rowCount;

            if (this.validatingType != value)
            {
                this.validatingType = value;
                //
                // first, update the value on the template cell.
                //
                mtbc = (DataGridViewMaskedTextBoxCell)this.CellTemplate;
                mtbc.ValidatingType = value;
                //
                // now set it on all cells in other rows as well.
                //
                if (this.DataGridView != null && this.DataGridView.Rows != null)
                {
                    rowCount = this.DataGridView.Rows.Count;
                    for (int x = 0; x < rowCount; x++)
                    {
                        dgvc = this.DataGridView.Rows.SharedRow(x).Cells[x];
                        if (dgvc is DataGridViewMaskedTextBoxCell)
                        {
                            mtbc = (DataGridViewMaskedTextBoxCell)dgvc;
                            mtbc.ValidatingType = value;
                        }
                    }
                }
            }
        }
    }

    //CUSTOM CODE
    /// <summary>
    /// Creates a copy of the column and copies the <see cref="ForeColor"/> field onto it.
    /// </summary>
    /// <returns>The cloned column.</returns>
    /// <remarks>
    /// The copy does not write <see cref="DataGridViewMaskedTextBoxOptions.foreClr"/>.
    /// <see cref="Mask"/>, <see cref="PromptChar"/>, <see cref="IncludeLiterals"/>, <see cref="IncludePrompt"/>, and <see cref="ValidatingType"/> stay at their default values on the copy.
    /// </remarks>
    public override object Clone()
    {
        var col = (DataGridViewMaskedTextBoxColumn)base.Clone();
        col.foreColor = this.foreColor;
        return col;
    }

    //  Routine to convert from boolean to DataGridViewTriState.
    private static DataGridViewTriState TriBool(bool value) => value ? DataGridViewTriState.True : DataGridViewTriState.False;
}
