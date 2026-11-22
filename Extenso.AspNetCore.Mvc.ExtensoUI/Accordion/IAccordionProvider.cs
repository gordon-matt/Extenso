namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes the opening and closing markup for an accordion and its panels.
/// </summary>
public interface IAccordionProvider
{
    /// <summary>
    /// Writes the opening markup for <paramref name="accordion"/>.
    /// </summary>
    /// <param name="accordion">The accordion whose attributes are applied to the opening element.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void BeginAccordion(Accordion accordion, TextWriter writer);

    /// <summary>
    /// Writes the opening markup for one accordion panel, including its heading, and leaves the content region open.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The heading text for the panel.</param>
    /// <param name="panelId">The identifier of the collapsible panel element.</param>
    /// <param name="parentAccordionId">The identifier of the parent <see cref="Accordion"/>.</param>
    /// <param name="expanded"><see langword="true"/> to render the panel expanded; <see langword="false"/> to render it collapsed.</param>
    void BeginAccordionPanel(TextWriter writer, string title, string panelId, string parentAccordionId, bool expanded);

    /// <summary>
    /// Writes the closing markup for <paramref name="accordion"/>.
    /// </summary>
    /// <param name="accordion">The accordion being closed.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndAccordion(Accordion accordion, TextWriter writer);

    /// <summary>
    /// Writes the closing markup for the current accordion panel.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndAccordionPanel(TextWriter writer);
}
