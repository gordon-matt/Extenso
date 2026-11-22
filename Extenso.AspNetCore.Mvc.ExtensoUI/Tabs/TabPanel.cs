using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes one tab panel and writes its closing markup when disposed.
/// </summary>
public class TabPanel : IDisposable
{
    private readonly TextWriter textWriter;
    private readonly IExtensoUIProvider provider;

    /// <summary>
    /// Gets the <c>id</c> written on the tab panel.
    /// </summary>
    public string Id { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the panel is the active panel.
    /// </summary>
    public bool IsActive { get; private set; }

    internal TabPanel(IExtensoUIProvider provider, TextWriter writer, string id, bool isActive = false)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        this.provider = provider;
        Id = id;
        IsActive = isActive;
        textWriter = writer;
        provider.TabsProvider.BeginTabPanel(this, textWriter);
    }

    /// <summary>
    /// Writes the tab panel's closing markup.
    /// </summary>
    public void Dispose() => provider.TabsProvider.EndTabPanel(textWriter);
}
