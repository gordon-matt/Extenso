using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes a <see cref="Tabs"/> element, its header tabs, and the panels opened inside its <see langword="using"/> block.
/// </summary>
/// <typeparam name="TModel">The type of the view model.</typeparam>
/// <remarks>
/// Construction opens the tab header. Call <see cref="Tab"/> for each tab before calling <see cref="BeginPanel"/>. Panels are opened in that same order, and the first tab is the active tab.
/// </remarks>
public class TabsBuilder<TModel> : BuilderBase<TModel, Tabs>
{
    private bool isHeaderClosed;
    private readonly Queue<string> tabIds;
    private bool writingContent;
    private string activeTabId;

    private bool isFirstTab = true;

    internal TabsBuilder(IHtmlHelper<TModel> htmlHelper, Tabs tabs)
        : base(htmlHelper, tabs)
    {
        tabIds = new Queue<string>();
        isHeaderClosed = false;
        writingContent = false;
        Element.Provider.TabsProvider.BeginTabsHeader(TextWriter);
    }

    /// <summary>
    /// Opens the next tab panel in the order established by <see cref="Tab"/>.
    /// </summary>
    /// <returns>The panel scope to dispose when the panel content is complete.</returns>
    /// <exception cref="InvalidOperationException">No tab was added with <see cref="Tab"/>.</exception>
    /// <remarks>
    /// The first call also writes the tab content wrapper and marks that panel active. Later calls write inactive panels.
    /// </remarks>
    public TabPanel BeginPanel()
    {
        writingContent = true;
        CloseHeader();
        if (tabIds.Count == 0)
        {
            throw new InvalidOperationException("Tab definition not found. Use AddTab() before creating a new panel.");
        }

        string tabId = tabIds.Dequeue();
        if (tabId == activeTabId)
        {
            Element.Provider.TabsProvider.BeginTabContent(TextWriter);
            isFirstTab = false;
            return new TabPanel(Element.Provider, TextWriter, tabId, true);
        }

        return new TabPanel(Element.Provider, TextWriter, tabId);
    }

    private void CheckBuilderState()
    {
        if (writingContent)
        {
            throw new InvalidOperationException("Tab definition cannot be mixed with content panels.");
        }
    }

    private void CloseHeader()
    {
        if (!isHeaderClosed)
        {
            Element.Provider.TabsProvider.EndTabsHeader(TextWriter);
            isHeaderClosed = true;
        }
    }

    /// <summary>
    /// Closes the tab header when it is still open, then writes the tab set's closing markup.
    /// </summary>
    public override void Dispose()
    {
        CloseHeader();

        // Close Tab Content Div:
        //element.Provider.TabsProvider.EndTabs((element as Tabs), textWriter);
        base.Dispose();
    }

    /// <summary>
    /// Writes one tab header and queues its panel.
    /// </summary>
    /// <param name="label">The visible text of the tab.</param>
    /// <param name="id">The identifier of the panel this tab activates.</param>
    /// <exception cref="ArgumentNullException"><paramref name="label"/> or <paramref name="id"/> is <see langword="null"/>, empty, or whitespace.</exception>
    /// <exception cref="InvalidOperationException"><see cref="BeginPanel"/> has already been called.</exception>
    /// <remarks>
    /// The first tab is written as the active tab. Each later tab is inactive.
    /// </remarks>
    public void Tab(string label, string id)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            throw new ArgumentNullException(nameof(label));
        }
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        CheckBuilderState();
        string tabId = id;
        tabIds.Enqueue(tabId);

        if (isFirstTab)
        {
            activeTabId = tabId;
            Element.Provider.TabsProvider.WriteTab(TextWriter, label, tabId, true);
            isFirstTab = false;
        }
        else
        {
            Element.Provider.TabsProvider.WriteTab(TextWriter, label, tabId, false);
        }
    }
}
