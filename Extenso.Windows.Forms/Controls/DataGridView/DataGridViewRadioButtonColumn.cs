//Source: http://msdn2.microsoft.com/en-us/library/aa730882(VS.80).aspx
using System.ComponentModel;
using System.Diagnostics;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Hosts <see cref="DataGridViewRadioButtonCell"/> cells that display a list of radio buttons.
/// </summary>
[DebuggerDisplay("Name = {Name}, Index = {Index}")]
public class DataGridViewRadioButtonColumn : DataGridViewColumn
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewRadioButtonColumn"/> class whose template is a <see cref="DataGridViewRadioButtonCell"/>.
    /// </summary>
    public DataGridViewRadioButtonColumn()
        : base(new DataGridViewRadioButtonCell())
    {
    }

    /// <summary>
    /// Gets or sets the template used to create cells for the column.
    /// </summary>
    /// <exception cref="InvalidCastException">
    /// Thrown when the assigned value is not <see langword="null"/> and is not a <see cref="DataGridViewRadioButtonCell"/> or a type derived from it.
    /// The exception message names the type <c>DataGridViewRadioButtonElements.DataGridViewRadioButtonCell</c>.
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
            var dataGridViewRadioButtonCell = value as DataGridViewRadioButtonCell;
            if (value != null && dataGridViewRadioButtonCell == null)
            {
                throw new InvalidCastException("Value provided for CellTemplate must be of type DataGridViewRadioButtonElements.DataGridViewRadioButtonCell or derive from it.");
            }
            base.CellTemplate = value;
        }
    }

    /// <summary>
    /// Gets or sets the data source that populates the radio buttons in every cell of the column.
    /// </summary>
    /// <remarks>The value is copied to the template cell and to each existing <see cref="DataGridViewRadioButtonCell"/>, and the column is then invalidated.</remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    [
        AttributeProvider(typeof(IListSource)),
        Category("Data"),
        DefaultValue(null),
        Description("The data source that populates the radio buttons."),
        RefreshProperties(RefreshProperties.Repaint)
    ]
    public object DataSource
    {
        get => this.RadioButtonCellTemplate == null
            ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
            : RadioButtonCellTemplate.DataSource;
        set
        {
            if (this.RadioButtonCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            this.RadioButtonCellTemplate.DataSource = value;
            if (this.DataGridView != null)
            {
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    if (dataGridViewRow.Cells[this.Index] is DataGridViewRadioButtonCell dataGridViewCell)
                    {
                        dataGridViewCell.DataSource = value;
                    }
                }
                this.DataGridView.InvalidateColumn(this.Index);
                // TODO: This column and/or grid rows may need to be autosized depending on their
                //       autosize settings. Call the autosizing methods to autosize the column, rows,
                //       column headers / row headers as needed.
            }
        }
    }

    /// <summary>
    /// Gets or sets the property or column that supplies the text shown beside each radio button.
    /// </summary>
    /// <remarks>The value is copied to the template cell and to each existing <see cref="DataGridViewRadioButtonCell"/>, and the column is then invalidated.</remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    [
        Category("Data"),
        DefaultValue(""),
        Description("A string that specifies the property or column from which to retrieve strings for display in the radio buttons."),
        Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design", typeof(System.Drawing.Design.UITypeEditor)),
        TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design")
    ]
    public string DisplayMember
    {
        get => this.RadioButtonCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : RadioButtonCellTemplate.DisplayMember;
        set
        {
            if (this.RadioButtonCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            this.RadioButtonCellTemplate.DisplayMember = value;
            if (this.DataGridView != null)
            {
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    if (dataGridViewRow.Cells[this.Index] is DataGridViewRadioButtonCell dataGridViewCell)
                    {
                        dataGridViewCell.DisplayMember = value;
                    }
                }
                this.DataGridView.InvalidateColumn(this.Index);
                // TODO: Add code to autosize the column and rows, the column headers,
                // the row headers, depending on the autosize settings of the grid.
            }
        }
    }

    /// <summary>
    /// Gets the items used as radio-button entries on the template cell.
    /// </summary>
    /// <remarks>
    /// Changes to this collection are not copied to cells that already exist.
    /// Call <see cref="NotifyItemsCollectionChanged"/> after editing the collection.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    [
        Category("Data"),
        Description("The collection of objects used as entries for the radio buttons."),
        DesignerSerializationVisibility(DesignerSerializationVisibility.Content),
        Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(System.Drawing.Design.UITypeEditor))
    ]
    public DataGridViewRadioButtonCell.ObjectCollection Items => this.RadioButtonCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : RadioButtonCellTemplate.Items;

    /// <summary>
    /// Gets or sets the maximum number of radio buttons displayed in each cell of the column.
    /// </summary>
    /// <remarks>
    /// The default is 3, and the value must be from 1 through 100.
    /// The setter updates the template through <see cref="DataGridViewRadioButtonCell.MaxDisplayedItems"/> and updates existing cells without invalidating them individually, then invalidates the column once.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than 1 or greater than 100.</exception>
    [
        Category("Behavior"),
        DefaultValue(DataGridViewRadioButtonCell.DATAGRIDVIEWRADIOBUTTONCELL_defaultMaxDisplayedItems),
        Description("The maximum number of radio buttons to display in the cells of the column.")
    ]
    public int MaxDisplayedItems
    {
        get => this.RadioButtonCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : RadioButtonCellTemplate.MaxDisplayedItems;
        set
        {
            if (this.MaxDisplayedItems != value)
            {
                this.RadioButtonCellTemplate.MaxDisplayedItems = value;
                if (this.DataGridView != null)
                {
                    var dataGridViewRows = this.DataGridView.Rows;
                    int rowCount = dataGridViewRows.Count;
                    for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                    {
                        var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                        if (dataGridViewRow.Cells[this.Index] is DataGridViewRadioButtonCell dataGridViewCell)
                        {
                            dataGridViewCell.MaxDisplayedItemsInternal = value;
                        }
                    }
                    this.DataGridView.InvalidateColumn(this.Index);
                    // TODO: Add code to autosize the column and rows, the column headers,
                    // the row headers, depending on the autosize settings of the grid.
                }
            }
        }
    }

    /// <summary>
    /// Gets the template cell as a <see cref="DataGridViewRadioButtonCell"/>.
    /// </summary>
    private DataGridViewRadioButtonCell RadioButtonCellTemplate => (DataGridViewRadioButtonCell)this.CellTemplate;

    /// <summary>
    /// Gets or sets the property or column that supplies the value stored for the selected radio button.
    /// </summary>
    /// <remarks>The value is copied to the template cell and to each existing <see cref="DataGridViewRadioButtonCell"/>, and the column is then invalidated.</remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="CellTemplate"/> is <see langword="null"/>. The exception message is "Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate."</exception>
    [
        Category("Data"),
        DefaultValue(""),
        Description("A string that specifies the property or column from which to get values that correspond to the radio buttons."),
        Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design", typeof(System.Drawing.Design.UITypeEditor)),
        TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design")
    ]
    public string ValueMember
    {
        get => this.RadioButtonCellTemplate == null
                ? throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.")
                : RadioButtonCellTemplate.ValueMember;
        set
        {
            if (this.RadioButtonCellTemplate == null)
            {
                throw new InvalidOperationException("Operation cannot be completed because this DataGridViewColumn does not have a CellTemplate.");
            }
            this.RadioButtonCellTemplate.ValueMember = value;
            if (this.DataGridView != null)
            {
                var dataGridViewRows = this.DataGridView.Rows;
                int rowCount = dataGridViewRows.Count;
                for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                {
                    var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                    if (dataGridViewRow.Cells[this.Index] is DataGridViewRadioButtonCell dataGridViewCell)
                    {
                        dataGridViewCell.ValueMember = value;
                    }
                }
                this.DataGridView.InvalidateColumn(this.Index);
                // TODO: Add code to autosize the column and rows, the column headers,
                // the row headers, depending on the autosize settings of the grid.
            }
        }
    }

    /// <summary>
    /// Copies the template cell's items onto every existing <see cref="DataGridViewRadioButtonCell"/> in the column and invalidates the column.
    /// </summary>
    /// <remarks>The method does nothing when the column does not belong to a <see cref="DataGridView"/>. Each target cell's items are cleared and then replaced.</remarks>
    public void NotifyItemsCollectionChanged()
    {
        if (this.DataGridView != null)
        {
            var dataGridViewRows = this.DataGridView.Rows;
            int rowCount = dataGridViewRows.Count;
            var cellTemplate = this.CellTemplate as DataGridViewRadioButtonCell;
            object[] items = new object[cellTemplate.Items.Count];
            cellTemplate.Items.CopyTo(items, 0);
            for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
            {
                var dataGridViewRow = dataGridViewRows.SharedRow(rowIndex);
                if (dataGridViewRow.Cells[this.Index] is DataGridViewRadioButtonCell dataGridViewCell)
                {
                    dataGridViewCell.Items.Clear();
                    dataGridViewCell.Items.AddRange(items);
                }
            }
            this.DataGridView.InvalidateColumn(this.Index);
            // This column and/or rows may need to be autosized.
        }
    }
}