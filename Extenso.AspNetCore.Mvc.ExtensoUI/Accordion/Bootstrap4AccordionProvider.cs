using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes Bootstrap 4 accordion markup.
/// </summary>
public class Bootstrap4AccordionProvider : IAccordionProvider
{
    #region IAccordionProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Bootstrap 4 accordion and adds the <c>accordion</c> class.
    /// </summary>
    /// <param name="accordion">The accordion whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginAccordion(Accordion accordion, TextWriter writer)
    {
        accordion.EnsureClass("accordion");

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(accordion.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes a Bootstrap 4 accordion card and leaves the <c>card-body</c> element open.
    /// Opens a <c>div</c> with class <c>card</c>.
    /// The header is a <c>div</c> with class <c>card-header</c> and an <c>id</c> formed from <paramref name="panelId"/> and <c>-heading</c>.
    /// Inside it, an <c>h5</c> with class <c>mb-0</c> contains a <c>button</c> whose text is <paramref name="title"/>, with classes <c>btn</c> and <c>btn-link</c>, <c>type</c> <c>button</c>, <c>data-toggle</c> <c>collapse</c>, <c>data-target</c> set to <c>#</c> plus <paramref name="panelId"/>, <c>aria-controls</c>, and <c>aria-expanded</c>.
    /// When <paramref name="expanded"/> is <see langword="false"/>, the button also has class <c>collapsed</c>.
    /// The collapse element is a <c>div</c> with class <c>collapse</c>, <c>id</c> <paramref name="panelId"/>, <c>aria-labelledby</c> pointing at the heading, and <c>data-parent</c> set to <c>#</c> plus <paramref name="parentAccordionId"/>.
    /// When <paramref name="expanded"/> is <see langword="true"/>, the collapse element also has class <c>show</c>.
    /// A <c>div</c> with class <c>card-body</c> is left open.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The text of the heading button.</param>
    /// <param name="panelId">The <c>id</c> of the collapse element and the suffix source for the heading <c>id</c>.</param>
    /// <param name="parentAccordionId">The accordion <c>id</c> written, with a leading <c>#</c>, into <c>data-parent</c>.</param>
    /// <param name="expanded"><see langword="true"/> to add the <c>show</c> class and set <c>aria-expanded</c> to <c>true</c>; <see langword="false"/> to add the <c>collapsed</c> class and set <c>aria-expanded</c> to <c>false</c>.</param>
    public void BeginAccordionPanel(TextWriter writer, string title, string panelId, string parentAccordionId, bool expanded)
    {
        writer.Write(@"<div class=""card"">");

        var panel = new FluentTagBuilder("div")
            .AddCssClass("card-header")
            .MergeAttribute("id", $"{panelId}-heading")
            .StartTag("h5")
                .AddCssClass("mb-0")
                .StartTag("button")
                    .AddCssClass($"btn btn-link{(expanded ? string.Empty : " collapsed")}")
                    .MergeAttribute("type", "button")
                    .MergeAttribute("data-toggle", "collapse")
                    .MergeAttribute("data-target", $"#{panelId}")
                    .MergeAttribute("aria-controls", panelId)
                    .MergeAttribute("aria-expanded", expanded ? "true" : "false")
                    .SetInnerHtml(title)
                .EndTag()
            .EndTag();

        writer.Write(panel.ToString());

        var collapse = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .AddCssClass($"collapse{(expanded ? " show" : string.Empty)}")
            .MergeAttribute("id", panelId)
            .MergeAttribute("aria-labelledby", $"{panelId}-heading")
            .MergeAttribute("data-parent", $"#{parentAccordionId}");

        writer.Write(collapse.ToString());
        writer.Write(@"<div class=""card-body"">");
    }

    /// <summary>
    /// Writes the closing <c>div</c> tag for the accordion opened by <see cref="BeginAccordion"/>.
    /// </summary>
    /// <param name="accordion">The accordion being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordion(Accordion accordion, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes the three closing <c>div</c> tags for the panel opened by <see cref="BeginAccordionPanel"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordionPanel(TextWriter writer) => writer.Write("</div></div></div>");

    #endregion IAccordionProvider Members
}
