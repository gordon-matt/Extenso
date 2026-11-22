using System.Diagnostics;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Represents a panel whose opening and closing markup is written by the active <see cref="IPanelProvider"/>.
/// </summary>
[DebuggerDisplay("Id = {Id}")]
public class Panel : HtmlElement
{
    /// <summary>
    /// Gets the <c>id</c> attribute written on the panel element.
    /// </summary>
    public string Id { get; private set; }

    /// <summary>
    /// Gets the <see cref="Extenso.AspNetCore.Mvc.ExtensoUI.State"/> that selects the panel's emphasis.
    /// </summary>
    public State State { get; private set; }

    /// <summary>
    /// Initializes the panel, assigns <paramref name="id"/> and <paramref name="state"/>, and copies <paramref name="htmlAttributes"/>.
    /// </summary>
    /// <param name="id">The element identifier, or <see langword="null"/> to generate one in the form <c>panel-{guid}</c>.</param>
    /// <param name="state">The visual emphasis. The default is <see cref="State.Primary"/>.</param>
    /// <param name="htmlAttributes">An anonymous object of additional HTML attributes, or <see langword="null"/>.</param>
    /// <remarks>
    /// An empty <paramref name="id"/> is kept. The assigned identifier replaces an <c>id</c> value supplied in <paramref name="htmlAttributes"/>.
    /// </remarks>
    public Panel(string id = null, State state = State.Primary, object htmlAttributes = null)
        : base(htmlAttributes)
    {
        id ??= $"panel-{Guid.NewGuid()}";
        Id = id;
        State = state;
        EnsureHtmlAttribute("id", Id);
    }

    /// <inheritdoc/>
    protected internal override void StartTag(TextWriter textWriter) => Provider.PanelProvider.BeginPanel(this, textWriter);

    /// <inheritdoc/>
    protected internal override void EndTag(TextWriter textWriter) => Provider.PanelProvider.EndPanel(this, textWriter);
}
