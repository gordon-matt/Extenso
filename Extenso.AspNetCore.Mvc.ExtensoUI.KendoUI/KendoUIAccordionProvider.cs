using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.KendoUI;

/// <summary>
/// Writes Kendo UI PanelBar markup for accordions.
/// </summary>
public class KendoUIAccordionProvider : IAccordionProvider
{
    private readonly BaseUIProvider uiProvider;

    /// <summary>
    /// Initializes the provider with the UI provider that queues the PanelBar script.
    /// </summary>
    /// <param name="uiProvider">The provider whose <see cref="BaseUIProvider.Scripts"/> collection receives the initialization script.</param>
    public KendoUIAccordionProvider(BaseUIProvider uiProvider)
    {
        this.uiProvider = uiProvider;
    }

    #region IAccordionProvider Members

    /// <summary>
    /// Writes the opening <c>ul</c> for a Kendo UI PanelBar and queues <c>kendoPanelBar</c> with <c>expandMode</c> <c>single</c> for <see cref="Accordion.Id"/>.
    /// </summary>
    /// <param name="accordion">The accordion whose attributes are written on the <c>ul</c> and whose <c>id</c> selects the widget.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginAccordion(Accordion accordion, TextWriter writer)
    {
        uiProvider.Scripts.Add(
$@"$('#{accordion.Id}').kendoPanelBar({{
    expandMode: 'single'
}});");

        var builder = new FluentTagBuilder("ul", TagRenderMode.StartTag)
            .MergeAttributes(accordion.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes an opening <c>li</c>, the <paramref name="title"/> text, and an opening <c>div</c> with class <c>k-content</c>.
    /// When <paramref name="expanded"/> is <see langword="true"/>, the <c>li</c> has class <c>k-state-active</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The text written before the content <c>div</c>.</param>
    /// <param name="panelId">The panel identifier. This implementation does not write it.</param>
    /// <param name="parentAccordionId">The parent accordion identifier. This implementation does not write it.</param>
    /// <param name="expanded"><see langword="true"/> to add class <c>k-state-active</c>; otherwise, <see langword="false"/>.</param>
    public void BeginAccordionPanel(TextWriter writer, string title, string panelId, string parentAccordionId, bool expanded)
    {
        var li = new FluentTagBuilder("li", TagRenderMode.StartTag);

        if (expanded)
        {
            li.AddCssClass("k-state-active");
        }

        writer.Write(li.ToString());
        writer.Write(title);
        writer.Write(@"<div class=""k-content"">");
    }

    /// <summary>
    /// Writes the closing <c>ul</c> tag for the accordion opened by <see cref="BeginAccordion"/>.
    /// </summary>
    /// <param name="accordion">The accordion being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordion(Accordion accordion, TextWriter writer) => writer.Write("</ul>");

    /// <summary>
    /// Writes the closing <c>div</c> and <c>li</c> tags for the panel opened by <see cref="BeginAccordionPanel"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordionPanel(TextWriter writer) => writer.Write("</div></li>");

    #endregion IAccordionProvider Members
}
