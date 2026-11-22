using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes one accordion panel and writes its closing markup when disposed.
/// </summary>
public class AccordionPanel : IDisposable
{
    private readonly TextWriter textWriter;
    private readonly IExtensoUIProvider provider;

    internal AccordionPanel(IExtensoUIProvider provider, TextWriter writer, string title, string panelId, string parentAccordionId, bool expanded = false)
    {
        if (string.IsNullOrEmpty(title))
        {
            throw new ArgumentNullException(nameof(title));
        }

        this.provider = provider;
        this.textWriter = writer;

        provider.AccordionProvider.BeginAccordionPanel(textWriter, title, panelId, parentAccordionId, expanded);
    }

    /// <summary>
    /// Writes the accordion panel's closing markup.
    /// </summary>
    public void Dispose() => provider.AccordionProvider.EndAccordionPanel(textWriter);
}
