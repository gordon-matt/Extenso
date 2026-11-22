using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes Bootstrap 3 accordion markup.
/// </summary>
public class Bootstrap3AccordionProvider : IAccordionProvider
{
    #region IAccordionProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Bootstrap 3 accordion after adding the <c>panel-group</c> class, <c>role</c> <c>tablist</c>, and <c>aria-multiselectable</c> <c>true</c>.
    /// </summary>
    /// <param name="accordion">The accordion whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginAccordion(Accordion accordion, TextWriter writer)
    {
        accordion.EnsureClass("panel-group");
        accordion.EnsureHtmlAttribute("role", "tablist");
        accordion.EnsureHtmlAttribute("aria-multiselectable", "true");

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(accordion.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes a Bootstrap 3 accordion panel and leaves the <c>panel-body</c> element open.
    /// Opens a <c>div</c> with classes <c>panel</c> and <c>panel-default</c>.
    /// The heading is a <c>div</c> with class <c>panel-heading</c>, <c>role</c> <c>tab</c>, and an <c>id</c> formed from <paramref name="panelId"/> and <c>-heading</c>.
    /// Inside it, an <c>h4</c> with class <c>panel-title</c> contains an <c>a</c> whose text is <paramref name="title"/>, with <c>data-toggle</c> <c>collapse</c>, <c>data-parent</c> set to <c>#</c> plus <paramref name="parentAccordionId"/>, <c>href</c> set to <c>#</c> plus <paramref name="panelId"/>, <c>aria-controls</c>, and <c>aria-expanded</c>.
    /// The collapse element is a <c>div</c> with classes <c>panel-collapse</c> and <c>collapse</c>, plus <c>in</c> when <paramref name="expanded"/> is <see langword="true"/>.
    /// It has <c>id</c> <paramref name="panelId"/>, <c>role</c> <c>tabpanel</c>, and <c>aria-labelledby</c> pointing at the heading.
    /// A <c>div</c> with class <c>panel-body</c> is left open.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The text of the heading link.</param>
    /// <param name="panelId">The <c>id</c> of the collapse element and the suffix source for the heading <c>id</c>.</param>
    /// <param name="parentAccordionId">The accordion <c>id</c> written, with a leading <c>#</c>, into <c>data-parent</c>.</param>
    /// <param name="expanded"><see langword="true"/> to include the <c>in</c> class and set <c>aria-expanded</c> to <c>true</c>; <see langword="false"/> to leave <c>in</c> off and set <c>aria-expanded</c> to <c>false</c>.</param>
    public void BeginAccordionPanel(TextWriter writer, string title, string panelId, string parentAccordionId, bool expanded)
    {
        writer.Write(@"<div class=""panel panel-default"">");

        var panel = new FluentTagBuilder("div")
            .AddCssClass("panel-heading")
            .MergeAttribute("role", "tab")
            .MergeAttribute("id", $"{panelId}-heading")
            .StartTag("h4")
                .AddCssClass("panel-title")
                .StartTag("a")
                    .MergeAttribute("data-toggle", "collapse")
                    .MergeAttribute("data-parent", $"#{parentAccordionId}")
                    .MergeAttribute("href", $"#{panelId}")
                    .MergeAttribute("aria-controls", panelId)
                    .MergeAttribute("aria-expanded", expanded ? "true" : "false")
                    .SetInnerHtml(title)
                .EndTag()
            .EndTag();

        writer.Write(panel.ToString());

        var collapse = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .AddCssClass(expanded ? "panel-collapse collapse in" : "panel-collapse collapse")
            .MergeAttribute("id", panelId)
            .MergeAttribute("role", "tabpanel")
            .MergeAttribute("aria-labelledby", $"{panelId}-heading");

        writer.Write(collapse.ToString());
        writer.Write(@"<div class=""panel-body"">");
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
