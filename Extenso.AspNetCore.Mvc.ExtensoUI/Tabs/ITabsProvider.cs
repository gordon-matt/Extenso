namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes the opening and closing markup for a tab set, its headers, and its panels.
/// </summary>
public interface ITabsProvider
{
    /// <summary>
    /// Writes the opening markup for <paramref name="tabs"/>.
    /// </summary>
    /// <param name="tabs">The tab set whose attributes are applied to the opening element.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void BeginTabs(Tabs tabs, TextWriter writer);

    /// <summary>
    /// Writes the opening markup for the tab header list.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    void BeginTabsHeader(TextWriter writer);

    /// <summary>
    /// Writes the opening markup for the region that contains tab panels.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    void BeginTabContent(TextWriter writer);

    /// <summary>
    /// Writes the opening markup for one tab panel and leaves it open for content.
    /// </summary>
    /// <param name="panel">The panel whose <see cref="TabPanel.Id"/> and <see cref="TabPanel.IsActive"/> value select the panel markup.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void BeginTabPanel(TabPanel panel, TextWriter writer);

    /// <summary>
    /// Writes the closing markup for the current tab panel.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndTabPanel(TextWriter writer);

    /// <summary>
    /// Writes the closing markup for the tab header list.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndTabsHeader(TextWriter writer);

    /// <summary>
    /// Writes the closing markup for <paramref name="tabs"/>.
    /// </summary>
    /// <param name="tabs">The tab set being closed.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    void EndTabs(Tabs tabs, TextWriter writer);

    /// <summary>
    /// Writes one tab header.
    /// </summary>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="label">The visible text of the tab.</param>
    /// <param name="tabId">The identifier of the panel this tab activates.</param>
    /// <param name="isActive"><see langword="true"/> to mark the tab as the selected tab; otherwise, <see langword="false"/>.</param>
    void WriteTab(TextWriter writer, string label, string tabId, bool isActive);
}
