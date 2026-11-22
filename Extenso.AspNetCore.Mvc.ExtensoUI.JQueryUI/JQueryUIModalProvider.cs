using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.JQueryUI;

/// <summary>
/// Writes jQuery UI dialog markup for modals.
/// </summary>
public class JQueryUIModalProvider : IModalProvider
{
    private string modalId;
    private readonly BaseUIProvider uiProvider;

    /// <summary>
    /// Initializes the provider with the UI provider that queues the dialog script.
    /// </summary>
    /// <param name="uiProvider">The provider whose <see cref="BaseUIProvider.Scripts"/> collection receives the initialization script.</param>
    public JQueryUIModalProvider(BaseUIProvider uiProvider)
    {
        this.uiProvider = uiProvider;
    }

    #region IModalProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a jQuery UI dialog, sets its <c>title</c> attribute to <c>Modal Dialog</c>, and queues <c>dialog</c> with <c>modal</c> <c>true</c> for <see cref="Modal.Id"/>.
    /// </summary>
    /// <param name="modal">The modal whose attributes are written on the <c>div</c> and whose <c>id</c> selects the widget.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginModal(Modal modal, TextWriter writer)
    {
        modalId = modal.Id;

        uiProvider.Scripts.Add(
$@"$(""#{modalId}"").dialog({{
    modal: true
}});");

        modal.EnsureHtmlAttribute("title", "Modal Dialog"); // this will be replaced in script...

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(modal.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening <c>div</c> for a dialog section.
    /// A header writes a <c>div</c> with class <c>modal-header</c>, a body writes a <c>div</c> with class <c>modal-body</c>, and a footer writes a <c>div</c> with class <c>modal-footer</c>.
    /// When <paramref name="title"/> is not <see langword="null"/> or empty, queues a script that sets the dialog element's <c>title</c> attribute to <paramref name="title"/>.
    /// </summary>
    /// <param name="section">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The dialog title passed to the queued script. The section markup does not include this text.</param>
    public void BeginModalSectionPanel(ModalSection section, TextWriter writer, string title = null)
    {
        if (!string.IsNullOrEmpty(title))
        {
            uiProvider.Scripts.Add($"$('#{modalId}').attr('title', '{title}')");
        }

        switch (section)
        {
            case ModalSection.Header:
                {
                    writer.Write(@"<div class=""modal-header"">");
                }
                break;

            case ModalSection.Body: writer.Write(@"<div class=""modal-body"">"); break;
            case ModalSection.Footer: writer.Write(@"<div class=""modal-footer"">"); break;
        }
    }

    /// <summary>
    /// Writes the closing <c>div</c> tag for the dialog opened by <see cref="BeginModal"/>.
    /// </summary>
    /// <param name="modal">The modal being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndModal(Modal modal, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the section opened by <see cref="BeginModalSectionPanel"/>.
    /// </summary>
    /// <param name="section">The section being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndModalSectionPanel(ModalSection section, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Returns a <c>button</c> with <c>type</c> <c>button</c>, classes <c>ui-button</c>, <c>ui-widget</c>, and <c>ui-corner-all</c>, and <c>id</c> <paramref name="modalId"/> plus <c>-launch-button</c>.
    /// Queues a click script that calls <c>dialog</c> with <c>open</c>. The element text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the dialog to open.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The launch button.</returns>
    public IHtmlContent ModalLaunchButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("button")
            .MergeAttribute("type", "button")
            .GenerateId($"{modalId}-launch-button")
            .AddCssClass("ui-button ui-widget ui-corner-all")
            .SetInnerHtml(text);

        uiProvider.Scripts.Add(
$@"$('#{modalId}-launch-button')
.bind('click', function() {{
    $('#{modalId}').dialog('open');
}});");

        return new HtmlString(builder.ToString());
    }

    /// <summary>
    /// Returns a <c>button</c> with <c>type</c> <c>button</c>, classes <c>ui-button</c>, <c>ui-widget</c>, and <c>ui-corner-all</c>, and <c>id</c> <paramref name="modalId"/> plus <c>-close-button</c>.
    /// Queues a click script that calls <c>dialog</c> with <c>close</c>. The element text is <paramref name="text"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the dialog to close.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes. This implementation does not apply them.</param>
    /// <returns>The close button.</returns>
    public IHtmlContent ModalCloseButton(string modalId, string text, object htmlAttributes = null)
    {
        var builder = new FluentTagBuilder("button")
            .MergeAttribute("type", "button")
            .GenerateId($"{modalId}-close-button")
            .AddCssClass("ui-button ui-widget ui-corner-all")
            .SetInnerHtml(text);

        uiProvider.Scripts.Add(
$@"$('#{modalId}-close-button')
.bind('click', function() {{
    $('#{modalId}').dialog('close');
}});");

        return new HtmlString(builder.ToString());
    }

    #endregion IModalProvider Members
}
