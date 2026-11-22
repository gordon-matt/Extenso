using System.Text.RegularExpressions;

namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods for <see cref="RichTextBox"/>.
/// </summary>
public static class RichTextBoxExtensions
{
    extension(RichTextBox richTextBox)
    {
        /// <summary>
        /// Highlights a span of text with a yellow background.
        /// </summary>
        /// <param name="startIndex">The zero-based index of the first character to highlight.</param>
        /// <param name="endIndex">The number of characters to highlight. This value is passed to <see cref="TextBoxBase.Select(int, int)"/> as the selection length.</param>
        public void Highlight(int startIndex, int endIndex) =>
            richTextBox.Highlight(startIndex, endIndex, Color.Yellow);

        /// <summary>
        /// Highlights a span of text with the specified background color.
        /// </summary>
        /// <param name="startIndex">The zero-based index of the first character to highlight.</param>
        /// <param name="endIndex">The number of characters to highlight. This value is passed to <see cref="TextBoxBase.Select(int, int)"/> as the selection length.</param>
        /// <param name="color">The background color applied to the span.</param>
        /// <remarks>The method replaces the current selection.</remarks>
        public void Highlight(int startIndex, int endIndex, Color color)
        {
            richTextBox.Select(startIndex, endIndex);
            richTextBox.SelectionBackColor = color;
        }

        /// <summary>
        /// Highlights every match of a regular expression with a yellow background.
        /// </summary>
        /// <param name="text">The regular expression pattern to match against <see cref="RichTextBox.Text"/>.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="text"/> is not a valid regular expression.</exception>
        public void HighlightAll(string text) =>
            richTextBox.HighlightAll(text, Color.Yellow);

        /// <summary>
        /// Highlights every match of a regular expression with the specified background color.
        /// </summary>
        /// <param name="text">The regular expression pattern to match against <see cref="RichTextBox.Text"/>. Metacharacters are not escaped.</param>
        /// <param name="color">The background color applied to each match.</param>
        /// <remarks>Each match becomes the current selection while its background is set. The last match remains selected.</remarks>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="text"/> is not a valid regular expression.</exception>
        public void HighlightAll(string text, Color color)
        {
            var regex = new Regex(text, RegexOptions.Compiled);

            foreach (Match match in regex.Matches(richTextBox.Text))
            {
                richTextBox.Highlight(match.Index, match.Length, color);
            }
        }
    }
}
