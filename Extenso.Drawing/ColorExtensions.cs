using System.Drawing;

namespace Extenso.Drawing;

/// <summary>
/// Provides extension methods for formatting a <see cref="Color"/> as text.
/// </summary>
public static class ColorExtensions
{
    extension(Color color)
    {
        /// <summary>
        /// Gets the red, green, and blue components as an uppercase hexadecimal string in the form #RRGGBB.
        /// </summary>
        public string Hex => $"#{color.R:X2}{color.G:X2}{color.B:X2}";

        /// <summary>
        /// Gets the red, green, and blue components as a decimal string in the form RGB(r,g,b).
        /// </summary>
        public string RGB => $"RGB({color.R},{color.G},{color.B})";
    }
}