using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes the opening tag of a UI element and writes the closing tag when the builder is disposed.
/// </summary>
/// <typeparam name="TModel">The type of the view model.</typeparam>
/// <typeparam name="T">The type of element this builder writes.</typeparam>
public abstract class BuilderBase<TModel, T> : IDisposable where T : HtmlElement
{
    // Fields
    /// <summary>
    /// Holds the element whose tags this builder writes.
    /// </summary>
    protected readonly T Element;

    /// <summary>
    /// Holds the view writer that receives the element's markup.
    /// </summary>
    protected readonly TextWriter TextWriter;

    /// <summary>
    /// Holds the HTML helper for the current view.
    /// </summary>
    protected readonly IHtmlHelper<TModel> HtmlHelper;

    // Methods
    /// <summary>
    /// Writes the opening tag of <paramref name="element"/> and stores <paramref name="htmlHelper"/>.
    /// </summary>
    /// <param name="htmlHelper">The HTML helper whose view writer receives the markup.</param>
    /// <param name="element">The element to render.</param>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/>.</exception>
    public BuilderBase(IHtmlHelper<TModel> htmlHelper, T element)
    {
        Element = element ?? throw new ArgumentNullException(nameof(element));

        TextWriter = htmlHelper.ViewContext.Writer;
        Element.StartTag(TextWriter);
        HtmlHelper = htmlHelper;
    }

    /// <summary>
    /// Writes the element's closing tag.
    /// </summary>
    public virtual void Dispose() => Element.EndTag(TextWriter);
}
