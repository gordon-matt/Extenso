using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Microsoft.AspNetCore.Html;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Selects which section of a modal to open.
/// </summary>
public enum ModalSection
{
    /// <summary>
    /// Selects the modal header.
    /// </summary>
    Header,
    /// <summary>
    /// Selects the modal body.
    /// </summary>
    Body,
    /// <summary>
    /// Selects the modal footer.
    /// </summary>
    Footer
}

/// <summary>
/// Writes one modal section and writes its closing markup when disposed.
/// </summary>
public class ModalSectionPanel : IDisposable
{
    private readonly TextWriter textWriter;
    private readonly IExtensoUIProvider provider;

    /// <summary>
    /// Gets the section that this scope opened.
    /// </summary>
    public ModalSection Section { get; private set; }

    internal ModalSectionPanel(IExtensoUIProvider provider, ModalSection section, TextWriter writer, string title = null)
    {
        this.provider = provider;
        Section = section;
        textWriter = writer;
        provider.ModalProvider.BeginModalSectionPanel(Section, textWriter, title);
    }

    /// <summary>
    /// Returns the close button from the active <see cref="IModalProvider"/>.
    /// </summary>
    /// <param name="modalId">The identifier passed to <see cref="IModalProvider.ModalCloseButton"/>.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The close button.</returns>
    public IHtmlContent ModalCloseButton(string modalId, string text, object htmlAttributes = null) => provider.ModalProvider.ModalCloseButton(modalId, text, htmlAttributes);

    /// <summary>
    /// Writes the modal section's closing markup.
    /// </summary>
    public void Dispose() => provider.ModalProvider.EndModalSectionPanel(Section, textWriter);
}
