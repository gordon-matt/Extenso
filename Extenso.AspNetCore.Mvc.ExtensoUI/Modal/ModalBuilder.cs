using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes a <see cref="Modal"/> and the sections opened inside its <see langword="using"/> block.
/// </summary>
/// <typeparam name="TModel">The type of the view model.</typeparam>
public class ModalBuilder<TModel> : BuilderBase<TModel, Modal>
{
    internal ModalBuilder(IHtmlHelper<TModel> htmlHelper, Modal modal)
        : base(htmlHelper, modal)
    {
    }

    /// <summary>
    /// Opens the modal header and returns the scope that closes it.
    /// </summary>
    /// <param name="title">The header text.</param>
    /// <returns>The section scope to dispose when the header content is complete.</returns>
    public ModalSectionPanel BeginHeader(string title) => new(Element.Provider, ModalSection.Header, TextWriter, title);

    /// <summary>
    /// Opens the modal body and returns the scope that closes it.
    /// </summary>
    /// <returns>The section scope to dispose when the body content is complete.</returns>
    public ModalSectionPanel BeginBody() => new(Element.Provider, ModalSection.Body, TextWriter);

    /// <summary>
    /// Opens the modal footer and returns the scope that closes it.
    /// </summary>
    /// <returns>The section scope to dispose when the footer content is complete.</returns>
    public ModalSectionPanel BeginFooter() => new(Element.Provider, ModalSection.Footer, TextWriter);

    /// <inheritdoc/>
    public override void Dispose() => base.Dispose();
}
