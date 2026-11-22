using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.KendoUI;

/// <summary>
/// Writes Kendo UI Window markup for modals.
/// </summary>
public class KendoUIModalProvider : IModalProvider
{
    private string title;

    private readonly BaseUIProvider uiProvider;

    /// <summary>
    /// Initializes the provider with the UI provider that queues the Window script.
    /// </summary>
    /// <param name="uiProvider">The provider whose <see cref="BaseUIProvider.Scripts"/> collection receives the initialization script.</param>
    public KendoUIModalProvider(BaseUIProvider uiProvider)
    {
        this.uiProvider = uiProvider;
    }

    #region IModalProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Kendo UI window.
    /// </summary>
    /// <param name="modal">The modal whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginModal(Modal modal, TextWriter writer)
    {
        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(modal.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening <c>div</c> for a modal section.
    /// A header stores <paramref name="title"/> and writes a <c>div</c> with class <c>modal-header</c>.
    /// A body writes a <c>div</c> with class <c>modal-body</c>.
    /// A footer writes a <c>div</c> with class <c>modal-footer</c>.
    /// </summary>
    /// <param name="section">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The window title stored for <see cref="EndModal"/> when <paramref name="section"/> is <see cref="ModalSection.Header"/>. The header markup does not include this text.</param>
    public void BeginModalSectionPanel(ModalSection section, TextWriter writer, string title = null)
    {
        switch (section)
        {
            case ModalSection.Header:
                {
                    this.title = title;
                    writer.Write(@"<div class=""modal-header"">");
                }
                break;

            case ModalSection.Body: writer.Write(@"<div class=""modal-body"">"); break;
            case ModalSection.Footer: writer.Write(@"<div class=""modal-footer"">"); break;
        }
    }

    /// <summary>
    /// Writes the closing <c>div</c> tag for the modal and queues a <c>kendoWindow</c> script for <see cref="Modal.Id"/>.
    /// The script sets <c>actions</c> to Maximize, Minimize, and Close, <c>modal</c>, <c>draggable</c>, and <c>resizable</c> to <c>true</c>, <c>title</c> to the stored header title, <c>width</c> to 500px, <c>height</c> to 300px, and <c>visible</c> to <c>false</c>, then calls <c>center</c>.
    /// </summary>
    /// <param name="modal">The modal whose <c>id</c> selects the widget.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <remarks>
    /// The title is inserted into the script as a single-quoted string. It is the title last passed to <see cref="BeginModalSectionPanel"/> for <see cref="ModalSection.Header"/>.
    /// </remarks>
    public void EndModal(Modal modal, TextWriter writer)
    {
        uiProvider.Scripts.Add(
$@"$('#{modal.Id}').kendoWindow({{
    actions: ['Maximize', 'Minimize', 'Close'],
    modal: true,
    draggable: true,
    resizable: true,
    title: '{title}',
    width: '500px',
    height: '300px',
    visible: false
}}).data('kendoWindow').center();");

        writer.Write("</div>");
    }

    /// <summary>
    /// Writes the closing <c>div</c> tag for the section opened by <see cref="BeginModalSectionPanel"/>.
    /// </summary>
    /// <param name="section">The section being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndModalSectionPanel(ModalSection section, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Returns a <c>span</c> with class <c>k-button</c> and <c>id</c> <paramref name="modalId"/> plus <c>-launch-button</c>, and queues a click script that calls <c>open</c> on the window.
    /// The element text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the window to open.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The launch button.</returns>
    public IHtmlContent ModalLaunchButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("span")
            .GenerateId($"{modalId}-launch-button")
            .AddCssClass("k-button")
            .SetInnerHtml(text);

        uiProvider.Scripts.Add(
$@"$('#{modalId}-launch-button')
.bind('click', function() {{
    $('#{modalId}').data('kendoWindow').open();
}});");

        return new HtmlString(builder.ToString());
    }

    /// <summary>
    /// Returns a <c>span</c> with class <c>k-button</c> and <c>id</c> <paramref name="modalId"/> plus <c>-close-button</c>, and queues a click script that calls <c>close</c> on the window.
    /// The element text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the window to close.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The close button.</returns>
    public IHtmlContent ModalCloseButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("span")
            .GenerateId($"{modalId}-close-button")
            .AddCssClass("k-button")
            .SetInnerHtml(text);

        uiProvider.Scripts.Add(
$@"$('#{modalId}-close-button')
.bind('click', function() {{
    $('#{modalId}').data('kendoWindow').close();
}});");

        return new HtmlString(builder.ToString());
    }

    #endregion IModalProvider Members
}
