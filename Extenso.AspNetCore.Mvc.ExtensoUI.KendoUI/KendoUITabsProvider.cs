using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.KendoUI;

/// <summary>
/// Writes Kendo UI TabStrip markup.
/// </summary>
public class KendoUITabsProvider : ITabsProvider
{
    private readonly BaseUIProvider uiProvider;

    /// <summary>
    /// Initializes the provider with the UI provider that queues the TabStrip script.
    /// </summary>
    /// <param name="uiProvider">The provider whose <see cref="BaseUIProvider.Scripts"/> collection receives the initialization script.</param>
    public KendoUITabsProvider(BaseUIProvider uiProvider)
    {
        this.uiProvider = uiProvider;
    }

    #region ITabsProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Kendo UI TabStrip and queues <c>kendoTabStrip</c> with a <c>fadeIn</c> open animation for <see cref="Tabs.Id"/>.
    /// </summary>
    /// <param name="tabs">The tab set whose attributes are written on the <c>div</c> and whose <c>id</c> selects the widget.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabs(Tabs tabs, TextWriter writer)
    {
        uiProvider.Scripts.Add(
$@"$('#{tabs.Id}').kendoTabStrip({{
    animation:  {{
        open: {{
            effects: 'fadeIn'
        }}
    }}
}});");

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
    /// Writes no markup.
    /// </summary>
    /// <param name="writer">The writer that receives the markup. The value is not read.</param>
    public void BeginTabContent(TextWriter writer)
    {
    }

    /// <summary>
    /// Writes an opening <c>div</c> tag for one tab panel.
    /// </summary>
    /// <param name="panel">The panel supplied by the builder. This implementation does not read <see cref="TabPanel.Id"/> or <see cref="TabPanel.IsActive"/>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabPanel(TabPanel panel, TextWriter writer) => writer.Write("<div>");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the panel opened by <see cref="BeginTabPanel"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabPanel(TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes the closing <c>ul</c> tag for the header opened by <see cref="BeginTabsHeader"/>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabsHeader(TextWriter writer) => writer.Write("</ul>");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the tab set opened by <see cref="BeginTabs"/>.
    /// </summary>
    /// <param name="tabs">The tab set being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabs(Tabs tabs, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes one tab header as an <c>li</c> with <c>role</c> <c>tab</c> and <c>aria-controls</c> set to <paramref name="tabId"/>.
    /// The element text is <paramref name="label"/>.
    /// When <paramref name="isActive"/> is <see langword="true"/>, the <c>li</c> also has class <c>k-state-active</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="label">The visible text of the tab.</param>
    /// <param name="tabId">The value of <c>aria-controls</c>.</param>
    /// <param name="isActive"><see langword="true"/> to add class <c>k-state-active</c>; otherwise, <see langword="false"/>.</param>
    public void WriteTab(TextWriter writer, string label, string tabId, bool isActive)
    {
        if (isActive)
        {
            writer.Write($@"<li role=""tab"" aria-controls=""{tabId}"" class=""k-state-active"">{label}</li>");
        }
        else
        {
            writer.Write($@"<li role=""tab"" aria-controls=""{tabId}"">{label}</li>");
        }
    }

    #endregion ITabsProvider Members
}
