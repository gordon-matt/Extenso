using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Foundation;

/// <summary>
/// Writes Foundation 6 tabs markup.
/// </summary>
public class FoundationTabsProvider : ITabsProvider
{
    private readonly string tabsId;

    /// <summary>
    /// Initializes the provider and assigns a generated <c>id</c> in the form <c>tabs-{guid}</c> for the tab list and tab content.
    /// </summary>
    /// <remarks>
    /// This <c>id</c> is separate from <see cref="Tabs.Id"/>.
    /// </remarks>
    public FoundationTabsProvider()
    {
        tabsId = $"tabs-{Guid.NewGuid()}";
    }

    #region ITabsProvider Members

    /// <summary>
    /// Writes no markup for the tab set element.
    /// </summary>
    /// <param name="tabs">The tab set supplied by the builder. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup. The value is not read.</param>
    public void BeginTabs(Tabs tabs, TextWriter writer)
    {
        //var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
        //    .MergeAttributes(tabs.HtmlAttributes);

        //string tag = builder.ToString();

        //writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening <c>ul</c> with class <c>tabs</c>, attribute <c>data-tabs</c>, and the generated <c>id</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabsHeader(TextWriter writer) => writer.Write($@"<ul class=""tabs"" data-tabs id=""{tabsId}"">");

    /// <summary>
    /// Writes the opening <c>div</c> with class <c>tabs-content</c> and <c>data-tabs-content</c> set to the generated <c>id</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginTabContent(TextWriter writer) => writer.Write($@"<div class=""tabs-content"" data-tabs-content=""{tabsId}"">");

    /// <summary>
    /// Writes the opening <c>div</c> for one Foundation 6 tab panel.
    /// The element has <c>id</c> <see cref="TabPanel.Id"/> and class <c>tabs-panel</c>.
    /// When <see cref="TabPanel.IsActive"/> is <see langword="true"/>, it also has class <c>is-active</c>.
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
        builder.AddCssClass("tabs-panel");

        if (panel.IsActive)
        {
            builder.AddCssClass("is-active");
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
    /// Writes the closing <c>div</c> tag for the content region opened by <see cref="BeginTabContent"/>.
    /// </summary>
    /// <param name="tabs">The tab set being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndTabs(Tabs tabs, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes one Foundation 6 tab header as an <c>li</c> with class <c>tabs-title</c> containing an <c>a</c>.
    /// The anchor text is <paramref name="label"/>, <c>data-tabs-target</c> is <paramref name="tabId"/>, and <c>href</c> is <c>#</c> plus <paramref name="tabId"/>.
    /// When <paramref name="isActive"/> is <see langword="true"/>, the <c>li</c> also has class <c>is-active</c> and the anchor has <c>aria-selected</c> <c>true</c>.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="label">The visible text of the tab.</param>
    /// <param name="tabId">The panel identifier written into <c>data-tabs-target</c> and <c>href</c>.</param>
    /// <param name="isActive"><see langword="true"/> to mark the tab active; otherwise, <see langword="false"/>.</param>
    public void WriteTab(TextWriter writer, string label, string tabId, bool isActive)
    {
        if (isActive)
        {
            writer.Write($@"<li class=""tabs-title is-active""><a data-tabs-target=""{tabId}"" href=""#{tabId}"" aria-selected=""true"">{label}</a></li>");
        }
        else
        {
            writer.Write($@"<li class=""tabs-title""><a data-tabs-target=""{tabId}"" href=""#{tabId}"">{label}</a></li>");
        }
    }

    #endregion ITabsProvider Members
}
