using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes an <see cref="Accordion"/> and the panels opened inside its <see langword="using"/> block.
/// </summary>
/// <typeparam name="TModel">The type of the view model.</typeparam>
public class AccordionBuilder<TModel> : BuilderBase<TModel, Accordion>
{
    internal AccordionBuilder(IHtmlHelper<TModel> htmlHelper, Accordion accordion)
        : base(htmlHelper, accordion)
    {
    }

    /// <summary>
    /// Opens an accordion panel and returns the scope that closes it.
    /// </summary>
    /// <param name="title">The heading text for the panel.</param>
    /// <param name="id">The identifier of the collapsible panel.</param>
    /// <param name="expanded"><see langword="true"/> to render the panel expanded; otherwise, <see langword="false"/>. The default is <see langword="false"/>.</param>
    /// <returns>The panel scope to dispose when the panel content is complete.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="title"/> is <see langword="null"/> or empty.</exception>
    public AccordionPanel BeginPanel(string title, string id, bool expanded = false) => new(Element.Provider, TextWriter, title, id, Element.Id, expanded);

    /// <inheritdoc/>
    public override void Dispose() => base.Dispose();
}
