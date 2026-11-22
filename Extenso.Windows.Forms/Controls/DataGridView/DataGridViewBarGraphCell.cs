namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Paints a cell value as a red bar scaled against the owning column's <see cref="DataGridViewBarGraphColumn.MaxValue"/>, with the formatted text drawn beside the bar.
/// </summary>
public class DataGridViewBarGraphCell : DataGridViewTextBoxCell
{
    /// <summary>
    /// Paints the cell background, a red bar proportional to the cell value, and the formatted text beside the bar.
    /// </summary>
    /// <param name="graphics">The graphics surface to draw on.</param>
    /// <param name="clipBounds">The clipping rectangle.</param>
    /// <param name="cellBounds">The bounds of the cell.</param>
    /// <param name="rowIndex">The index of the row that contains the cell.</param>
    /// <param name="cellState">The state of the cell.</param>
    /// <param name="value">The raw cell value used to size the bar.</param>
    /// <param name="formattedValue">The text drawn beside the bar.</param>
    /// <param name="errorText">The error text passed to the base painting of the background.</param>
    /// <param name="cellStyle">The style applied to the cell.</param>
    /// <param name="advancedBorderStyle">The border style passed to the base painting of the background.</param>
    /// <param name="paintParts">The parts requested by the grid. The base call paints them with an empty formatted value so the text is drawn only by this method.</param>
    /// <remarks>
    /// <para>
    /// <see cref="DBNull"/>, a value that cannot be converted, and a zero value are all treated as 1 before scaling.
    /// The bar width is that value divided by <see cref="DataGridViewBarGraphColumn.MaxValue"/>, times the width left after the maximum-value text.
    /// </para>
    /// <para>The method calls <see cref="DataGridViewBarGraphColumn.CalcMaxValue"/> before measuring the bar. Selected cells use the selection foreground color for the text.</para>
    /// </remarks>
    protected override void Paint(
        Graphics graphics,
        Rectangle clipBounds,
        Rectangle cellBounds,
        int rowIndex,
        DataGridViewElementStates cellState,
        object value,
        object formattedValue,
        string errorText,
        DataGridViewCellStyle cellStyle,
        DataGridViewAdvancedBorderStyle advancedBorderStyle,
        DataGridViewPaintParts paintParts)
    {
        base.Paint(
            graphics, clipBounds, cellBounds, rowIndex, cellState, value,
            string.Empty, errorText, cellStyle, advancedBorderStyle, paintParts);

        //  Get the value of the cell:
        decimal cellValue;

        try
        {
            cellValue = Convert.IsDBNull(value) ? 0 : Convert.ToDecimal(value);
        }
        catch { cellValue = 0; }

        //  If cell value is 0, you still
        //  want to show something, so set the value
        //  to 1.
        if (cellValue == 0) { cellValue = 1; }

        const int HORIZONTALOFFSET = 1;
        const int SPACER = 4;

        //  Get the parent column and the maximum value:
        var parent = (DataGridViewBarGraphColumn)this.OwningColumn;

        // Calculate the maximum value in the parent
        // column. This code only runs once, but it
        // needs to be called from a location in which
        // you know the data binding has completed:
        parent.CalcMaxValue();
        long maxValue = parent.MaxValue;

        var fnt = parent.InheritedStyle.Font;
        var maxValueSize = graphics.MeasureString(maxValue.ToString(), fnt);
        float availableWidth = cellBounds.Width - maxValueSize.Width - SPACER - (HORIZONTALOFFSET * 2);
        cellValue = Convert.ToDecimal(Convert.ToDouble(cellValue) / maxValue * availableWidth);

        const int VERTOFFSET = 4;
        var newRect = new RectangleF(cellBounds.X + HORIZONTALOFFSET, cellBounds.Y + VERTOFFSET, Convert.ToSingle(cellValue), cellBounds.Height - (VERTOFFSET * 2));
        graphics.FillRectangle(Brushes.Red, newRect);

        string cellText = formattedValue.ToString();
        var textSize = graphics.MeasureString(cellText, fnt);

        //  Calculate where text would start:
        var textStart = new PointF(
            Convert.ToSingle(
                HORIZONTALOFFSET + cellValue + SPACER),
                (cellBounds.Height - textSize.Height) / 2);

        //  Calculate the correct color:
        var textColor = parent.InheritedStyle.ForeColor;
        if ((cellState & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected)
        { textColor = parent.InheritedStyle.SelectionForeColor; }

        // Draw the text:
        using var brush = new SolidBrush(textColor);
        graphics.DrawString(cellText, fnt, brush, cellBounds.X + textStart.X, cellBounds.Y + textStart.Y);
    }
}
