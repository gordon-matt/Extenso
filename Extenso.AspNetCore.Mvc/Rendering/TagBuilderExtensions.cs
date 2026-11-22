using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.Rendering;

/// <summary>
/// Provides extension methods for rendering a <see cref="TagBuilder"/> to a string.
/// </summary>
public static class TagBuilderExtensions
{
    extension(TagBuilder tagBuilder)
    {
        /// <summary>
        /// Renders this tag to a string with <see cref="HtmlEncoder.Default"/>.
        /// </summary>
        /// <returns>The encoded HTML produced by <see cref="Microsoft.AspNetCore.Html.IHtmlContent.WriteTo(System.IO.TextWriter, System.Text.Encodings.Web.HtmlEncoder)"/>.</returns>
        public string Build()
        {
            using var stringWriter = new StringWriter();
            tagBuilder.WriteTo(stringWriter, HtmlEncoder.Default);
            return stringWriter.ToString();
        }
    }
}