using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes a <see cref="Panel"/> and the sections opened inside its <see langword="using"/> block.
/// </summary>
/// <typeparam name="TModel">The type of the view model.</typeparam>
public class PanelBuilder<TModel> : BuilderBase<TModel, Panel>
{
    internal PanelBuilder(IHtmlHelper<TModel> htmlHelper, Panel panel)
        : base(htmlHelper, panel)
    {
    }

    // TODO: Support html attributes
    /// <summary>
    /// Opens the panel heading and returns the scope that closes it.
    /// </summary>
    /// <param name="title">The heading text.</param>
    /// <returns>The section scope to dispose when the heading content is complete.</returns>
    public PanelSection BeginHeader(string title) => new(Element.Provider, PanelSectionType.Heading, TextWriter, title);

    /// <summary>
    /// Opens the panel body and returns the scope that closes it.
    /// </summary>
    /// <returns>The section scope to dispose when the body content is complete.</returns>
    public PanelSection BeginBody() => new(Element.Provider, PanelSectionType.Body, TextWriter);

    /// <summary>
    /// Opens the panel footer and returns the scope that closes it.
    /// </summary>
    /// <returns>The section scope to dispose when the footer content is complete.</returns>
    public PanelSection BeginFooter() => new(Element.Provider, PanelSectionType.Footer, TextWriter);

    /// <inheritdoc/>
    public override void Dispose() => base.Dispose();
}
