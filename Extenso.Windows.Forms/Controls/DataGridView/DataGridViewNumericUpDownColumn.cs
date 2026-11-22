//Source: http://msdn2.microsoft.com/en-us/library/aa730881(VS.80).aspx
using System.ComponentModel;
using System.Diagnostics;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Hosts <see cref="DataGridViewNumericUpDownCell"/> cells that edit a <see cref="decimal"/> with a <see cref="NumericUpDown"/>.
/// </summary>
[DebuggerDisplay("Name = {Name}, Index = {Index}")]
public class DataGridViewNumericUpDownColumn : DataGridViewColumn
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewNumericUpDownColumn"/> class whose template is a <see cref="DataGridViewNumericUpDownCell"/>.
    /// </summary>
    public DataGridViewNumericUpDownColumn()
        : base(new DataGridViewNumericUpDownCell())
    {
    }

    /// <summary>
    /// Gets or sets the template used to create cells for the column.
    /// </summary>
    /// <exception cref="InvalidCastException">
    /// Thrown when the assigned value is not <see langword="null"/> and is not a <see cref="DataGridViewNumericUpDownCell"/> or a type derived from it.
    /// The exception message names the type <c>DataGridViewNumericUpDownElements.DataGridViewNumericUpDownCell</c>.
    /// </exception>
    [
        Browsable(false),
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)
    ]
    public override DataGridViewCell CellTemplate
    {
        get => base.CellTemplate;
        set
        {
            var dataGridViewNumericUpDownCell = value as DataGridViewNumericUpDownCell;
            if (value != null && dataGridViewNumericUpDownCell == null)
            {
                throw new InvalidCastException("Value provided for CellTemplate must be of type DataGridViewNumericUpDownElements.DataGridViewNumericUpDownCell or derive from it.");
            }
            base.CellTemplate = value;
        }
    }

    /// <summary>
    /// Gets or sets the number of decimal places displayed by every cell in the column.
    /// </summary>
    /// <remarks>
    /// The default is 0. The value must be from 0 through 99.
    /// The setter updates the template and each existing cell, then invalidates the column once.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than 0 or greater than 99.</exception>
    [
        Category("Appearance"),
        DefaultValue(DataGridViewNumericUpDownCell.DATAGRIDVIEWNUMERICUPDOWNCELL_defaultDecimalPlaces),
        Description("Indicates the number of decimal places to display.")
    ]
    public int DecimalPlaces
    {
        get => this.NumericUpDownCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : NumericUpDownCellTemplate.DecimalPlaces;
        set
        {
            if (this.NumericUpDownCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            // Update the template cell so that subsequent cloned cells use the new value.
            this.NumericUpDownCellTemplate.DecimalPlaces = value;
            if (this.DataGridView != null)
            {
                // Update all the existing DataGridViewNumericUpDownCell cells in the column accordingly.
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    // Be careful not to unshare rows unnecessarily.
                    // This could have severe performance repercussions.
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    var dataGridViewCell = dataGridViewRow.Cells[this.Index] as DataGridViewNumericUpDownCell;
                    // Call the internal SetDecimalPlaces method instead of the property to avoid invalidation
                    // of each cell. The whole column is invalidated later in a single operation for better performance.
                    dataGridViewCell?.SetDecimalPlaces(rowIndex, value);
                }
                this.DataGridView.InvalidateColumn(this.Index);
                // TODO: Call the grid's autosizing methods to autosize the column, rows, column headers / row headers as needed.
            }
        }
    }

    /// <summary>
    /// Gets or sets the amount added or subtracted when a cell's up or down button is clicked.
    /// </summary>
    /// <remarks>
    /// The default is 1. The value must be greater than or equal to 0.
    /// The setter updates the template and each existing cell. It does not invalidate the column, because the increment is not painted.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than 0.</exception>
    [
        Category("Data"),
        Description("Indicates the amount to increment or decrement on each button click.")
    ]
    public decimal Increment
    {
        get => this.NumericUpDownCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : NumericUpDownCellTemplate.Increment;
        set
        {
            if (this.NumericUpDownCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            this.NumericUpDownCellTemplate.Increment = value;
            if (this.DataGridView != null)
            {
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    var dataGridViewCell = dataGridViewRow.Cells[this.Index] as DataGridViewNumericUpDownCell;
                    dataGridViewCell?.SetIncrement(rowIndex, value);
                }
            }
        }
    }

    /// <summary>
    /// Gets or sets the maximum value allowed in every cell of the column.
    /// </summary>
    /// <remarks>
    /// The default is 100. The setter updates the template and each existing cell, clamps a cell value that is above the new maximum, and invalidates the column.
    /// When the new maximum is less than a cell's minimum, that minimum is lowered to the new maximum.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    [
        Category("Data"),
        Description("Indicates the maximum value for the numeric up-down cells."),
        RefreshProperties(RefreshProperties.All)
    ]
    public decimal Maximum
    {
        get => this.NumericUpDownCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : NumericUpDownCellTemplate.Maximum;
        set
        {
            if (this.NumericUpDownCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            this.NumericUpDownCellTemplate.Maximum = value;
            if (this.DataGridView != null)
            {
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    var dataGridViewCell = dataGridViewRow.Cells[this.Index] as DataGridViewNumericUpDownCell;
                    dataGridViewCell?.SetMaximum(rowIndex, value);
                }
                this.DataGridView.InvalidateColumn(this.Index);
                // TODO: This column and/or grid rows may need to be autosized depending on their
                //       autosize settings. Call the autosizing methods to autosize the column, rows,
                //       column headers / row headers as needed.
            }
        }
    }

    /// <summary>
    /// Gets or sets the minimum value allowed in every cell of the column.
    /// </summary>
    /// <remarks>
    /// The default is 0. The setter updates the template and each existing cell, clamps a cell value that is below the new minimum, and invalidates the column.
    /// When the new minimum is greater than a cell's maximum, that maximum is raised to the new minimum.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    [
        Category("Data"),
        Description("Indicates the minimum value for the numeric up-down cells."),
        RefreshProperties(RefreshProperties.All)
    ]
    public decimal Minimum
    {
        get => this.NumericUpDownCellTemplate == null
            ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
            : NumericUpDownCellTemplate.Minimum;
        set
        {
            if (this.NumericUpDownCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            this.NumericUpDownCellTemplate.Minimum = value;
            if (this.DataGridView != null)
            {
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    var dataGridViewCell = dataGridViewRow.Cells[this.Index] as DataGridViewNumericUpDownCell;
                    dataGridViewCell?.SetMinimum(rowIndex, value);
                }
                this.DataGridView.InvalidateColumn(this.Index);
                // TODO: This column and/or grid rows may need to be autosized depending on their
                //       autosize settings. Call the autosizing methods to autosize the column, rows,
                //       column headers / row headers as needed.
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether every cell inserts the current culture's thousands separator.
    /// </summary>
    /// <remarks>The default is <see langword="false"/>. The setter updates the template and each existing cell, then invalidates the column.</remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    [
        Category("Data"),
        DefaultValue(DataGridViewNumericUpDownCell.DATAGRIDVIEWNUMERICUPDOWNCELL_defaultThousandsSeparator),
        Description("Indicates whether the thousands separator will be inserted between every three decimal digits.")
    ]
    public bool ThousandsSeparator
    {
        get => this.NumericUpDownCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : NumericUpDownCellTemplate.ThousandsSeparator;
        set
        {
            if (this.NumericUpDownCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            this.NumericUpDownCellTemplate.ThousandsSeparator = value;
            if (this.DataGridView != null)
            {
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    var dataGridViewCell = dataGridViewRow.Cells[this.Index] as DataGridViewNumericUpDownCell;
                    dataGridViewCell?.SetThousandsSeparator(rowIndex, value);
                }
                this.DataGridView.InvalidateColumn(this.Index);
                // TODO: This column and/or grid rows may need to be autosized depending on their
                //       autosize settings. Call the autosizing methods to autosize the column, rows,
                //       column headers / row headers as needed.
            }
        }
    }

    /// <summary>
    /// Gets the template cell as a <see cref="DataGridViewNumericUpDownCell"/>.
    /// </summary>
    private DataGridViewNumericUpDownCell NumericUpDownCellTemplate => (DataGridViewNumericUpDownCell)this.CellTemplate;

    /// <summary>
    /// Indicates whether the <see cref="Increment"/> property should be persisted.
    /// </summary>
    /// <returns><see langword="true"/> when <see cref="Increment"/> differs from 1; otherwise, <see langword="false"/>.</returns>
    private bool ShouldSerializeIncrement() => !this.Increment.Equals(DataGridViewNumericUpDownCell.DATAGRIDVIEWNUMERICUPDOWNCELL_defaultIncrement);

    /// <summary>
    /// Indicates whether the <see cref="Maximum"/> property should be persisted.
    /// </summary>
    /// <returns><see langword="true"/> when <see cref="Maximum"/> differs from 100; otherwise, <see langword="false"/>.</returns>
    private bool ShouldSerializeMaximum() => !this.Maximum.Equals(DataGridViewNumericUpDownCell.DATAGRIDVIEWNUMERICUPDOWNCELL_defaultMaximum);

    /// <summary>
    /// Indicates whether the <see cref="Minimum"/> property should be persisted.
    /// </summary>
    /// <returns><see langword="true"/> when <see cref="Minimum"/> differs from 0; otherwise, <see langword="false"/>.</returns>
    private bool ShouldSerializeMinimum() => !this.Minimum.Equals(DataGridViewNumericUpDownCell.DATAGRIDVIEWNUMERICUPDOWNCELL_defaultMinimum);
}