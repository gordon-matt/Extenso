using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Foundation;

/// <summary>
/// Writes Foundation 6 reveal modal markup.
/// </summary>
public class FoundationModalProvider : IModalProvider
{
    private readonly BaseUIProvider uiProvider;

    /// <summary>
    /// Initializes the provider.
    /// </summary>
    /// <param name="uiProvider">The UI provider supplied by <see cref="Foundation6UIProvider"/>. No method reads the value.</param>
    public FoundationModalProvider(BaseUIProvider uiProvider)
    {
        this.uiProvider = uiProvider;
    }

    #region IModalProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Foundation 6 reveal modal.
    /// Adds the <c>reveal</c> class, sets <c>id</c> to <see cref="Modal.Id"/>, and sets <c>data-reveal</c> to an empty value.
    /// </summary>
    /// <param name="modal">The modal whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginModal(Modal modal, TextWriter writer)
    {
        modal.EnsureClass("reveal");
        modal.EnsureHtmlAttribute("id", modal.Id);
        modal.EnsureHtmlAttribute("data-reveal", string.Empty);

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(modal.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening markup for a reveal section.
    /// A header writes a <c>div</c> with class <c>modal-header</c> containing a <c>button</c> with class <c>close-button</c> and <c>data-close</c>, a <c>span</c> with the multiplication sign, and an <c>h1</c> with class <c>modal-title</c> whose text is <paramref name="title"/>.
    /// A body writes an opening <c>div</c> with class <c>modal-body</c>.
    /// A footer writes an opening <c>div</c> with class <c>modal-footer</c>.
    /// </summary>
    /// <param name="section">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The header text. Body and footer sections do not write it.</param>
    public void BeginModalSectionPanel(ModalSection section, TextWriter writer, string title = null)
    {
        switch (section)
        {
            case ModalSection.Header:
                {
                    writer.Write(@"<div class=""modal-header"">");

                    writer.Write(
$@"<button type=""button"" class=""close-button"" data-close aria-label=""Close"">
    <span aria-hidden=""true"">&times;</span>
</button>
<h1 class=""modal-title"">{title}</h1>");
                }
                break;

            case ModalSection.Body: writer.Write(@"<div class=""modal-body"">"); break;
            case ModalSection.Footer: writer.Write(@"<div class=""modal-footer"">"); break;
        }
    }

    /// <summary>
    /// Writes the closing <c>div</c> tag for the section opened by <see cref="BeginModalSectionPanel"/>.
    /// </summary>
    /// <param name="section">The section being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndModalSectionPanel(ModalSection section, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes two closing <c>div</c> tags.
    /// </summary>
    /// <param name="modal">The modal being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <remarks>
    /// <see cref="BeginModal"/> writes one opening <c>div</c>.
    /// </remarks>
    public void EndModal(Modal modal, TextWriter writer) => writer.Write("</div></div>");

    /// <summary>
    /// Returns a Foundation 6 button that opens the reveal modal.
    /// The <c>button</c> has classes <c>button</c> and <c>primary</c>, <c>type</c> <c>button</c>, and <c>data-open</c> set to <paramref name="modalId"/>.
    /// Its text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the modal to open.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The launch button.</returns>
    public IHtmlContent ModalLaunchButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("button")
            .AddCssClass("button primary")
            .MergeAttribute("type", "button")
            .MergeAttribute("data-open", $"{modalId}")
            .SetInnerHtml(text);

        return new HtmlString(builder.ToString());
    }

    /// <summary>
    /// Returns a Foundation 6 button whose <c>onclick</c> attribute is a function expression that calls <c>foundation</c> with <c>close</c> on <paramref name="modalId"/>.
    /// The <c>button</c> has classes <c>button</c> and <c>secondary</c> and <c>type</c> <c>button</c>. Its text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The identifier inserted into the <c>onclick</c> script.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The close button.</returns>
    public IHtmlContent ModalCloseButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("button")
            .AddCssClass("button secondary")
            .MergeAttribute("type", "button")
            .MergeAttribute("onclick", $"function() {{ $('#{modalId}').foundation('close'); }}")
            .SetInnerHtml(text);

        return new HtmlString(builder.ToString());
    }

    #endregion IModalProvider Members
}
