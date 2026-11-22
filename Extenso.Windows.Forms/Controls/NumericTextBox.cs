using System.ComponentModel;
using System.Globalization;

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// A text box that accepts numeric characters and rejects other typed input.
/// </summary>
[ToolboxBitmap(typeof(TextBox)),
ToolboxItem(true),
Description("Custom TextBox, Accepts Numerical Input Only")]
public partial class NumericTextBox : TextBox
{
    /// <summary>
    /// Gets or sets a value indicating whether a space can be typed.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool AllowSpace { set; get; } = false;

    /// <summary>
    /// Parses <see cref="TextBox.Text"/> as a <see cref="decimal"/> using the current culture.
    /// </summary>
    /// <returns>The parsed decimal value.</returns>
    /// <exception cref="FormatException">Thrown when the text is not a decimal number.</exception>
    /// <exception cref="OverflowException">Thrown when the text is outside the range of <see cref="decimal"/>.</exception>
    public decimal DecimalValue => decimal.Parse(Text);

    /// <summary>
    /// Parses <see cref="TextBox.Text"/> as an <see cref="int"/> using the current culture.
    /// </summary>
    /// <returns>The parsed integer value.</returns>
    /// <exception cref="FormatException">Thrown when the text is not an integer.</exception>
    /// <exception cref="OverflowException">Thrown when the text is outside the range of <see cref="int"/>.</exception>
    public int IntValue => int.Parse(Text);

    // Restricts the entry of characters to digits (including hex), the negative sign,
    // the decimal point, and editing keystrokes (backspace).
    /// <summary>
    /// Accepts digits, the current culture's numeric separators and negative sign, and rejects other characters.
    /// </summary>
    /// <param name="e">The key-press data. <see cref="KeyPressEventArgs.Handled"/> is set when the character is rejected.</param>
    /// <remarks>
    /// The base implementation runs first.
    /// Backspace is accepted, and so is any key pressed while Control or Alt is down.
    /// A space is accepted only when <see cref="AllowSpace"/> is <see langword="true"/>.
    /// A separator is recognized only when that culture's separator is a single character equal to the key.
    /// </remarks>
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);

        var numberFormatInfo = CultureInfo.CurrentCulture.NumberFormat;
        string decimalSeparator = numberFormatInfo.NumberDecimalSeparator;
        string groupSeparator = numberFormatInfo.NumberGroupSeparator;
        string negativeSign = numberFormatInfo.NegativeSign;

        string keyInput = e.KeyChar.ToString();

        if (char.IsDigit(e.KeyChar))
        {
            // Digits are OK
        }
        else if (keyInput.Equals(decimalSeparator) || keyInput.Equals(groupSeparator) || keyInput.Equals(negativeSign))
        {
            // Decimal separator is OK
        }
        else if (e.KeyChar == '\b')
        {
            // Backspace key is OK
        }
        else if ((ModifierKeys & (Keys.Control | Keys.Alt)) != 0)
        {
            // Let the edit control handle control and alt key combinations
        }
        else if (AllowSpace && e.KeyChar == ' ')
        {
        }
        else
        {
            // Consume this invalid key and beep
            e.Handled = true;
            //    MessageBeep();
        }
    }
}
