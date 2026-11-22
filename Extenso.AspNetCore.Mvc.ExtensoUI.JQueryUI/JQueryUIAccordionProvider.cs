using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.JQueryUI;

/// <summary>
/// Writes jQuery UI accordion markup.
/// </summary>
public class JQueryUIAccordionProvider : IAccordionProvider
{
    private readonly BaseUIProvider uiProvider;

    /// <summary>
    /// Initializes the provider with the UI provider that queues the accordion script.
    /// </summary>
    /// <param name="uiProvider">The provider whose <see cref="BaseUIProvider.Scripts"/> collection receives the initialization script.</param>
    public JQueryUIAccordionProvider(BaseUIProvider uiProvider)
    {
        this.uiProvider = uiProvider;
    }

    #region IAccordionProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a jQuery UI accordion and queues <c>accordion()</c> for <see cref="Accordion.Id"/>.
    /// </summary>
    /// <param name="accordion">The accordion whose attributes are written on the <c>div</c> and whose <c>id</c> selects the widget.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginAccordion(Accordion accordion, TextWriter writer)
    {
        uiProvider.Scripts.Add($@"$('#{accordion.Id}').accordion();");

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(accordion.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes an <c>h3</c> whose text is <paramref name="title"/> and an opening <c>div</c> for the panel content.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The heading text.</param>
    /// <param name="panelId">The panel identifier. This implementation does not write it.</param>
    /// <param name="parentAccordionId">The parent accordion identifier. This implementation does not write it.</param>
    /// <param name="expanded">The expanded flag. This implementation does not write it.</param>
    public void BeginAccordionPanel(TextWriter writer, string title, string panelId, string parentAccordionId, bool expanded) => writer.Write($"<h3>{title}</h3><div>");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the panel opened by <see cref="BeginAccordionPanel"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordionPanel(TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the accordion opened by <see cref="BeginAccordion"/>.
    /// </summary>
    /// <param name="accordion">The accordion being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndAccordion(Accordion accordion, TextWriter writer) => writer.Write("</div>");

    #endregion IAccordionProvider Members
}
