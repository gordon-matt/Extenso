namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes the opening and closing markup for a panel and its heading, body, and footer.
/// </summary>
public interface IPanelProvider
{
    /// <summary>
    /// Writes the opening markup for <paramref name="panel"/>, using <see cref="Panel.State"/> to choose the emphasis.
    /// </summary>
    /// <param name="panel">The panel whose attributes and <see cref="Panel.State"/> are applied to the opening element.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void BeginPanel(Panel panel, TextWriter writer);

    /// <summary>
    /// Writes the opening markup for a heading, body, or footer section.
    /// </summary>
    /// <param name="sectionType">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The heading text when <paramref name="sectionType"/> is <see cref="PanelSectionType.Heading"/>. Other sections do not render it.</param>
    void BeginPanelSection(PanelSectionType sectionType, TextWriter writer, string title = null);

    /// <summary>
    /// Writes the closing markup for <paramref name="panel"/>.
    /// </summary>
    /// <param name="panel">The panel being closed.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndPanel(Panel panel, TextWriter writer);

    /// <summary>
    /// Writes the closing markup for the section identified by <paramref name="sectionType"/>.
    /// </summary>
    /// <param name="sectionType">The section being closed.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndPanelSection(PanelSectionType sectionType, TextWriter writer);
}
