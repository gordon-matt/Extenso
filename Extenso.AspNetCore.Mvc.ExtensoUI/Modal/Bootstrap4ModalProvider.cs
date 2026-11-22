using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes Bootstrap 4 modal markup.
/// </summary>
public class Bootstrap4ModalProvider : IModalProvider
{
    #region IModalProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Bootstrap 4 modal.
    /// Adds the <c>modal</c> class, sets <c>tabindex</c> to <c>-1</c>, <c>role</c> to <c>dialog</c>, <c>aria-labelledby</c> to the modal <c>id</c> plus <c>-label</c>, and <c>aria-hidden</c> to <c>true</c>.
    /// </summary>
    /// <param name="modal">The modal whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginModal(Modal modal, TextWriter writer)
    {
        modal.EnsureClass("modal");
        modal.EnsureHtmlAttribute("tabindex", "-1");
        modal.EnsureHtmlAttribute("role", "dialog");
        modal.EnsureHtmlAttribute("aria-labelledby", $"{modal.Id}-label");
        modal.EnsureHtmlAttribute("aria-hidden", "true");

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(modal.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening markup for a Bootstrap 4 modal section.
    /// A header opens a <c>div</c> with class <c>modal-dialog</c> and <c>role</c> <c>document</c>, and a <c>div</c> with class <c>modal-content</c>, then a <c>div</c> with class <c>modal-header</c> containing an <c>h5</c> with class <c>modal-title</c> whose text is <paramref name="title"/>, followed by a <c>button</c> with class <c>close</c>, <c>data-dismiss</c> <c>modal</c>, and a <c>span</c> with the multiplication sign.
    /// A body writes an opening <c>div</c> with class <c>modal-body</c>.
    /// A footer writes an opening <c>div</c> with class <c>modal-footer</c>.
    /// </summary>
    /// <param name="section">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The header text. Body and footer sections do not write it.</param>
    /// <remarks>
    /// The <c>modal-dialog</c> and <c>modal-content</c> elements stay open until <see cref="EndModal"/>.
    /// </remarks>
    public void BeginModalSectionPanel(ModalSection section, TextWriter writer, string title = null)
    {
        switch (section)
        {
            case ModalSection.Header:
                {
                    writer.Write(@"<div class=""modal-dialog"" role=""document""><div class=""modal-content"">");

                    writer.Write(@"<div class=""modal-header"">");

                    writer.Write(
$@"<h5 class=""modal-title"">{title}</h5>
<button type=""button"" class=""close"" data-dismiss=""modal"" aria-label=""Close"">
    <span aria-hidden=""true"">&times;</span>
</button>");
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
    /// Writes three closing <c>div</c> tags for the modal.
    /// </summary>
    /// <param name="modal">The modal being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <remarks>
    /// Two of the tags close the wrappers opened with <see cref="ModalSection.Header"/>.
    /// </remarks>
    public void EndModal(Modal modal, TextWriter writer) =>
        //writer.Write("</div>");
        writer.Write("</div></div></div>");

    /// <summary>
    /// Returns a Bootstrap 4 button that opens the modal.
    /// The <c>button</c> has <c>type</c> <c>button</c>, classes <c>btn</c> and <c>btn-primary</c>, <c>data-toggle</c> <c>modal</c>, and <c>data-target</c> <c>#</c> plus <paramref name="modalId"/>.
    /// Its text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the modal to open.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The launch button.</returns>
    public IHtmlContent ModalLaunchButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("button")
            .MergeAttribute("type", "button")
            .AddCssClass("btn btn-primary")
            .MergeAttribute("data-toggle", "modal")
            .MergeAttribute("data-target", $"#{modalId}")
            .SetInnerHtml(text);

        return new HtmlString(builder.ToString());
    }

    /// <summary>
    /// Returns a Bootstrap 4 button that dismisses a modal.
    /// The <c>button</c> has <c>type</c> <c>button</c>, classes <c>btn</c> and <c>btn-secondary</c>, and <c>data-dismiss</c> <c>modal</c>.
    /// Its text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The modal identifier. This implementation does not write it.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The close button.</returns>
    public IHtmlContent ModalCloseButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("button")
            .MergeAttribute("type", "button")
            .AddCssClass("btn btn-secondary")
            .MergeAttribute("data-dismiss", "modal")
            .SetInnerHtml(text);

        return new HtmlString(builder.ToString());
    }

    #endregion IModalProvider Members
}
