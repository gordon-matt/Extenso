using Microsoft.AspNetCore.Html;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes modal markup and the buttons that open or dismiss a modal.
/// </summary>
public interface IModalProvider
{
    /// <summary>
    /// Writes the opening markup for <paramref name="modal"/>.
    /// </summary>
    /// <param name="modal">The modal whose attributes are applied to the opening element.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void BeginModal(Modal modal, TextWriter writer);

    /// <summary>
    /// Writes the opening markup for a header, body, or footer section.
    /// </summary>
    /// <param name="section">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The header text when <paramref name="section"/> is <see cref="ModalSection.Header"/>. Other sections do not render it.</param>
    void BeginModalSectionPanel(ModalSection section, TextWriter writer, string title = null);

    /// <summary>
    /// Writes the closing markup for <paramref name="modal"/>.
    /// </summary>
    /// <param name="modal">The modal being closed.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndModal(Modal modal, TextWriter writer);

    /// <summary>
    /// Writes the closing markup for the section identified by <paramref name="section"/>.
    /// </summary>
    /// <param name="section">The section being closed.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndModalSectionPanel(ModalSection section, TextWriter writer);

    /// <summary>
    /// Returns a button that opens the modal identified by <paramref name="modalId"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the modal to open.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The launch button.</returns>
    /// <remarks>
    /// The providers in this library do not apply <paramref name="htmlAttributes"/>.
    /// </remarks>
    IHtmlContent ModalLaunchButton(string modalId, string text, object htmlAttributes = null);

    /// <summary>
    /// Returns a button that dismisses the modal identified by <paramref name="modalId"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the modal to close.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The close button.</returns>
    /// <remarks>
    /// The providers in this library do not apply <paramref name="htmlAttributes"/>.
    /// </remarks>
    IHtmlContent ModalCloseButton(string modalId, string text, object htmlAttributes = null);
}
