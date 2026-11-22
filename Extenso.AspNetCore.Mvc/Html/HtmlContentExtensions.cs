using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;

namespace Extenso.AspNetCore.Mvc.Html;

/// <summary>
/// Provides extension methods for reading an <see cref="IHtmlContent"/> value as a string.
/// </summary>
public static class HtmlContentExtensions
{
    extension(IHtmlContent htmlContent)
    {
        /// <summary>
        /// Renders this content to a string with <see cref="HtmlEncoder.Default"/>.
        /// </summary>
        /// <returns>The encoded HTML produced by <see cref="IHtmlContent.WriteTo"/>.</returns>
        public string GetString()
        {
            using var stringWriter = new StringWriter();
            htmlContent.WriteTo(stringWriter, HtmlEncoder.Default);
            return stringWriter.ToString();
        }
    }
}