using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Extenso.AspNetCore.Mvc.ViewFeatures;

/// <summary>
/// Provides helpers related to <see cref="TemplateInfo"/> HTML field ids.
/// </summary>
public static class TemplateInfoExtensions
{
    extension(TemplateInfo templateInfo)
    {
        /// <summary>
        /// Returns an HTML id for <paramref name="partialFieldName"/> with invalid characters replaced by hyphens.
        /// </summary>
        /// <param name="partialFieldName">The field name to sanitize.</param>
        /// <returns>The id produced by <see cref="TagBuilder.CreateSanitizedId(string, string)"/> using <c>-</c> as the replacement.</returns>
        /// <remarks>The <see cref="TemplateInfo"/> receiver is not used. The name is not prefixed with a template prefix.</remarks>
        public static string GetFullHtmlFieldId(string partialFieldName) =>
            TagBuilder.CreateSanitizedId(partialFieldName, "-");
    }
}