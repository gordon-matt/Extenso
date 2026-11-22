using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes Bootstrap 3 tab markup.
/// </summary>
public class Bootstrap3TabsProvider : ITabsProvider
{
    #region ITabsProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Bootstrap 3 tab set after adding <c>role</c> <c>tabpanel</c> and the <c>tabbable</c> class.
    /// </summary>
    /// <param name="tabs">The tab set whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabs(Tabs tabs, TextWriter writer)
    {
        tabs.EnsureHtmlAttribute("role", "tabpanel");
        tabs.EnsureClass("tabbable");

        var builder = new TagBuilder("div")
        {
            TagRenderMode = TagRenderMode.StartTag
        };

        builder.MergeAttributes(tabs.HtmlAttributes);
        string tag = builder.Build();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening <c>ul</c> with classes <c>nav</c> and <c>nav-tabs</c> and <c>role</c> <c>tablist</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabsHeader(TextWriter writer) => writer.Write(@"<ul class=""nav nav-tabs"" role=""tablist"">");

    /// <summary>
    /// Writes the opening <c>div</c> with class <c>tab-content</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabContent(TextWriter writer) => writer.Write(@"<div class=""tab-content"">");

    /// <summary>
    /// Writes the opening <c>div</c> for one Bootstrap 3 tab panel.
    /// The element has <c>id</c> <see cref="TabPanel.Id"/>, <c>role</c> <c>tabpanel</c>, and class <c>tab-pane</c>.
    /// When <see cref="TabPanel.IsActive"/> is <see langword="true"/>, it also has class <c>active</c>.
    /// </summary>
    /// <param name="panel">The panel that supplies the <c>id</c> and active state.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabPanel(TabPanel panel, TextWriter writer)
    {
        var builder = new TagBuilder("div")
        {
            TagRenderMode = TagRenderMode.StartTag
        };

        builder.MergeAttribute("id", panel.Id);
        builder.MergeAttribute("role", "tabpanel");
        builder.AddCssClass("tab-pane");

        if (panel.IsActive)
        {
            builder.AddCssClass("active");
        }

        writer.Write(builder.Build());
    }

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
    /// Writes two closing <c>div</c> tags for the content region opened by <see cref="BeginTabContent"/> and the element opened by <see cref="BeginTabs"/>.
    /// </summary>
    /// <param name="tabs">The tab set being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabs(Tabs tabs, TextWriter writer) => writer.Write("</div></div>");

    /// <summary>
    /// Writes one Bootstrap 3 tab header as an <c>li</c> with <c>role</c> <c>presentation</c> containing an <c>a</c>.
    /// The anchor text is <paramref name="label"/>.
    /// Its <c>href</c> is <c>#</c> plus <paramref name="tabId"/>, and it has <c>aria-controls</c>, <c>role</c> <c>tab</c>, and <c>data-toggle</c> <c>tab</c>.
    /// When <paramref name="isActive"/> is <see langword="true"/>, the <c>li</c> also has class <c>active</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="label">The visible text of the tab.</param>
    /// <param name="tabId">The identifier of the panel this tab activates.</param>
    /// <param name="isActive"><see langword="true"/> to add class <c>active</c> to the <c>li</c>; otherwise, <see langword="false"/>.</param>
    public void WriteTab(TextWriter writer, string label, string tabId, bool isActive)
    {
        if (isActive)
        {
            writer.Write($@"<li role=""presentation"" class=""active""><a href=""#{tabId}"" aria-controls=""{tabId}"" role=""tab"" data-toggle=""tab"">{label}</a></li>");
        }
        else
        {
            writer.Write($@"<li role=""presentation""><a href=""#{tabId}"" aria-controls=""{tabId}"" role=""tab"" data-toggle=""tab"">{label}</a></li>");
        }
    }

    #endregion ITabsProvider Members
}
