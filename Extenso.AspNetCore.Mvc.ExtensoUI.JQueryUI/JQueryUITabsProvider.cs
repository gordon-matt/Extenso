using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.JQueryUI;

/// <summary>
/// Writes jQuery UI tabs markup.
/// </summary>
public class JQueryUITabsProvider : ITabsProvider
{
    private readonly BaseUIProvider uiProvider;

    /// <summary>
    /// Initializes the provider with the UI provider that queues the tabs script.
    /// </summary>
    /// <param name="uiProvider">The provider whose <see cref="BaseUIProvider.Scripts"/> collection receives the initialization script.</param>
    public JQueryUITabsProvider(BaseUIProvider uiProvider)
    {
        this.uiProvider = uiProvider;
    }

    #region ITabsProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a jQuery UI tab set and queues <c>tabs()</c> for <see cref="Tabs.Id"/>.
    /// </summary>
    /// <param name="tabs">The tab set whose attributes are written on the <c>div</c> and whose <c>id</c> selects the widget.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabs(Tabs tabs, TextWriter writer)
    {
        uiProvider.Scripts.Add($@"$('#{tabs.Id}').tabs();");

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(tabs.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes an opening <c>ul</c> tag for the tab headers.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabsHeader(TextWriter writer) => writer.Write("<ul>");

    /// <summary>
    /// Writes one tab header as an <c>li</c> containing an <c>a</c>.
    /// The anchor text is <paramref name="label"/> and its <c>href</c> is <c>#</c> plus <paramref name="tabId"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="label">The visible text of the tab.</param>
    /// <param name="tabId">The identifier appended to <c>href</c>.</param>
    /// <param name="isActive">The active flag. This implementation does not write it.</param>
    public void WriteTab(TextWriter writer, string label, string tabId, bool isActive) => writer.Write($@"<li><a href=""#{tabId}"">{label}</a></li>");

    /// <summary>
    /// Writes the closing <c>ul</c> tag for the header opened by <see cref="BeginTabsHeader"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabsHeader(TextWriter writer) => writer.Write("</ul>");

    /// <summary>
    /// Writes no markup.
    /// </summary>
    /// <param name="writer">The writer that receives the markup. The value is not read.</param>
    public void BeginTabContent(TextWriter writer)
    {
    }

    /// <summary>
    /// Writes an opening <c>div</c> whose <c>id</c> is <see cref="TabPanel.Id"/>.
    /// </summary>
    /// <param name="panel">The panel that supplies the <c>id</c>. <see cref="TabPanel.IsActive"/> is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabPanel(TabPanel panel, TextWriter writer) => writer.Write($@"<div id=""{panel.Id}"">");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the panel opened by <see cref="BeginTabPanel"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabPanel(TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the tab set opened by <see cref="BeginTabs"/>.
    /// </summary>
    /// <param name="tabs">The tab set being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabs(Tabs tabs, TextWriter writer) => writer.Write("</div>");

    #endregion ITabsProvider Members
}
