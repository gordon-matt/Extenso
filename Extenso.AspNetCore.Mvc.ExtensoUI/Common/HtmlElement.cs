using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Stores the attributes of a UI element and writes its opening and closing markup through an <see cref="IExtensoUIProvider"/>.
/// </summary>
public abstract class HtmlElement
{
    /// <summary>
    /// Gets the HTML attributes written on the element's opening tag.
    /// </summary>
    public IDictionary<string, object> HtmlAttributes { get; private set; }

    /// <summary>
    /// Initializes the element and copies <paramref name="htmlAttributes"/> into <see cref="HtmlAttributes"/>.
    /// </summary>
    /// <param name="htmlAttributes">An anonymous object of HTML attributes, or <see langword="null"/>.</param>
    public HtmlElement(object htmlAttributes)
    {
        HtmlAttributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
    }

    internal IExtensoUIProvider Provider { get; set; }

    /// <summary>
    /// Writes the opening markup for this element.
    /// </summary>
    /// <param name="textWriter">The writer that receives the markup.</param>
    protected internal abstract void StartTag(TextWriter textWriter);

    /// <summary>
    /// Writes the closing markup for this element.
    /// </summary>
    /// <param name="textWriter">The writer that receives the markup.</param>
    protected internal abstract void EndTag(TextWriter textWriter);

    /// <summary>
    /// Appends <paramref name="className"/> to the element's CSS classes.
    /// </summary>
    /// <param name="className">The CSS class to append.</param>
    public void EnsureClass(string className) => HtmlAttributes.EnsureCssClass(className);

    /// <summary>
    /// Sets an HTML attribute on <see cref="HtmlAttributes"/>.
    /// </summary>
    /// <param name="key">The attribute name.</param>
    /// <param name="value">The attribute value.</param>
    /// <param name="replaceExisting"><see langword="true"/> to replace an existing value; <see langword="false"/> to append <paramref name="value"/> after a space. The default is <see langword="true"/>.</param>
    public void EnsureHtmlAttribute(string key, string value, bool replaceExisting = true) =>
        HtmlAttributes.EnsureHtmlAttribute(key, value, replaceExisting);
}
