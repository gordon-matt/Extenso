using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Selects which section of a panel to open.
/// </summary>
public enum PanelSectionType : byte
{
    /// <summary>
    /// Selects the panel heading.
    /// </summary>
    Heading,
    /// <summary>
    /// Selects the panel body.
    /// </summary>
    Body,
    /// <summary>
    /// Selects the panel footer.
    /// </summary>
    Footer
}

/// <summary>
/// Writes one panel section and writes its closing markup when disposed.
/// </summary>
public class PanelSection : IDisposable
{
    private readonly TextWriter textWriter;
    private readonly IExtensoUIProvider provider;

    /// <summary>
    /// Gets the section that this scope opened.
    /// </summary>
    public PanelSectionType SectionType { get; private set; }

    // TODO: Support html attributes
    internal PanelSection(IExtensoUIProvider provider, PanelSectionType sectionType, TextWriter writer, string title = null)
    {
        this.provider = provider;
        SectionType = sectionType;
        textWriter = writer;
        provider.PanelProvider.BeginPanelSection(SectionType, textWriter, title);
    }

    /// <summary>
    /// Writes the panel section's closing markup.
    /// </summary>
    public void Dispose() => provider.PanelProvider.EndPanelSection(SectionType, textWriter);
}
