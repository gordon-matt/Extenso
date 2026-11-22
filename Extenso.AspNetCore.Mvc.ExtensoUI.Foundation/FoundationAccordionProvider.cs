using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Foundation;

/// <summary>
/// Writes Foundation 6 accordion markup.
/// </summary>
public class FoundationAccordionProvider : IAccordionProvider
{
    #region IAccordionProvider Members

    /// <summary>
    /// Writes the opening <c>ul</c> for a Foundation 6 accordion after adding the <c>accordion</c> class and an empty <c>data-accordion</c> attribute.
    /// </summary>
    /// <param name="accordion">The accordion whose attributes are written on the <c>ul</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginAccordion(Accordion accordion, TextWriter writer)
    {
        accordion.EnsureClass("accordion");
        accordion.EnsureHtmlAttribute("data-accordion", string.Empty);

        var builder = new FluentTagBuilder("ul", TagRenderMode.StartTag)
            .MergeAttributes(accordion.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes an opening <c>li</c> with class <c>accordion-item</c>, an <c>a</c> with class <c>accordion-title</c> and <c>href</c> <c>#</c> whose text is <paramref name="title"/>, and an opening <c>div</c> with class <c>accordion-content</c> and <c>data-tab-content</c>.
    /// When <paramref name="expanded"/> is <see langword="true"/>, the <c>li</c> also has class <c>is-active</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The heading text.</param>
    /// <param name="panelId">The panel identifier. This implementation does not write it.</param>
    /// <param name="parentAccordionId">The parent accordion identifier. This implementation does not write it.</param>
    /// <param name="expanded"><see langword="true"/> to add class <c>is-active</c>; otherwise, <see langword="false"/>.</param>
    public void BeginAccordionPanel(TextWriter writer, string title, string panelId, string parentAccordionId, bool expanded)
    {
        var li = new FluentTagBuilder("li", TagRenderMode.StartTag)
            .AddCssClass("accordion-item");

        if (expanded)
        {
            li.AddCssClass("is-active");
        }

        writer.Write(li.ToString());
        writer.Write($@"<a href=""#"" class=""accordion-title"">{title}</a>");
        writer.Write(@"<div class=""accordion-content"" data-tab-content>");
    }

    /// <summary>
    /// Writes the closing <c>div</c> and <c>li</c> tags for the panel opened by <see cref="BeginAccordionPanel"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordionPanel(TextWriter writer) => writer.Write("</div></li>");

    /// <summary>
    /// Writes the closing <c>ul</c> tag for the accordion opened by <see cref="BeginAccordion"/>.
    /// </summary>
    /// <param name="accordion">The accordion being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordion(Accordion accordion, TextWriter writer) => writer.Write("</ul>");

    #endregion IAccordionProvider Members
}
