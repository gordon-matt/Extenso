using System.Diagnostics;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Represents an accordion whose opening and closing markup is written by the active <see cref="IAccordionProvider"/>.
/// </summary>
[DebuggerDisplay("Id = {Id}")]
public class Accordion : HtmlElement
{
    /// <summary>
    /// Gets the <c>id</c> attribute written on the accordion element.
    /// </summary>
    public string Id { get; private set; }

    /// <summary>
    /// Initializes the accordion, assigns <paramref name="id"/>, and copies <paramref name="htmlAttributes"/>.
    /// </summary>
    /// <param name="id">The element identifier, or <see langword="null"/> or empty to generate one in the form <c>accordion-{guid}</c>.</param>
    /// <param name="htmlAttributes">An anonymous object of additional HTML attributes, or <see langword="null"/>.</param>
    /// <remarks>
    /// The assigned identifier replaces an <c>id</c> value supplied in <paramref name="htmlAttributes"/>.
    /// </remarks>
    public Accordion(string id = null, object htmlAttributes = null)
        : base(htmlAttributes)
    {
        if (string.IsNullOrEmpty(id))
        {
            id = $"accordion-{Guid.NewGuid()}";
        }

        Id = id;
        EnsureHtmlAttribute("id", Id);
    }

    /// <inheritdoc/>
    protected internal override void StartTag(TextWriter textWriter) => Provider.AccordionProvider.BeginAccordion(this, textWriter);

    /// <inheritdoc/>
    protected internal override void EndTag(TextWriter textWriter) => Provider.AccordionProvider.EndAccordion(this, textWriter);
}
