using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

/// <summary>
/// Provides shared anchor, button, and script behavior for a concrete UI library provider.
/// </summary>
public abstract class BaseUIProvider : IExtensoUIProvider
{
    /// <summary>
    /// Gets or sets the JavaScript statements returned by <see cref="RenderScripts"/>.
    /// </summary>
    /// <remarks>
    /// Reading the property creates an empty collection when no value has been stored.
    /// </remarks>
    public ICollection<string> Scripts
    {
        get => field ??= [];
        set => field = value;
    }

    #region IExtensoUIProvider Members

    /// <summary>
    /// Returns the queued JavaScript statements separated by line breaks, then clears <see cref="Scripts"/>.
    /// </summary>
    /// <returns>The queued script text.</returns>
    public virtual IHtmlContent RenderScripts()
    {
        var result = new HtmlString(string.Join(Environment.NewLine, Scripts));
        Scripts.Clear();
        return result;
    }

    #region General

    /// <summary>
    /// Returns an <c>a</c> element whose text is <paramref name="text"/> and whose CSS class comes from <see cref="GetButtonCssClass"/>.
    /// Sets <c>href</c> to the URL for <paramref name="actionName"/>, <paramref name="controllerName"/>, and <paramref name="routeValues"/>, and merges <paramref name="htmlAttributes"/>.
    /// </summary>
    /// <param name="html">The view HTML helper. This implementation does not read it.</param>
    /// <param name="text">The link text.</param>
    /// <param name="state">The visual state passed to <see cref="GetButtonCssClass"/>.</param>
    /// <param name="actionName">The name of the target action.</param>
    /// <param name="controllerName">The name of the target controller.</param>
    /// <param name="routeValues">The route values for the URL, or <see langword="null"/>.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the anchor, or <see langword="null"/>.</param>
    /// <returns>The anchor element.</returns>
    /// <remarks>
    /// The URL is produced by the <see cref="IUrlHelper"/> stored when <see cref="ApplicationBuilderExtensions.UseExtensoUI{TProvider}"/> runs.
    /// An attribute that <paramref name="htmlAttributes"/> already supplies is left unchanged.
    /// </remarks>
    public virtual IHtmlContent ActionLink(IHtmlHelper html, string text, State state, string actionName, string controllerName, object routeValues = null, object htmlAttributes = null)
    {
        string stateCss = GetButtonCssClass(state);

        var builder = new FluentTagBuilder("a")
            .MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes))
            .MergeAttribute("href", Internal.UrlHelper.Action(actionName, controllerName, routeValues))
            .AddCssClass(stateCss)
            .SetInnerHtml(text);

        return new HtmlString(builder.ToString());
    }

    /// <summary>
    /// Returns a <c>button</c> with <c>type</c> <c>button</c>, text <paramref name="text"/>, and the CSS class from <see cref="GetButtonCssClass"/>.
    /// Merges <paramref name="htmlAttributes"/>. When <paramref name="onClick"/> is not <see langword="null"/> or empty, sets <c>onclick</c> to that script.
    /// </summary>
    /// <param name="text">The button text.</param>
    /// <param name="state">The visual state passed to <see cref="GetButtonCssClass"/>.</param>
    /// <param name="onClick">The script for the <c>onclick</c> attribute, or <see langword="null"/> or empty to omit it.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The button element.</returns>
    /// <remarks>
    /// An attribute that <paramref name="htmlAttributes"/> already supplies is left unchanged.
    /// </remarks>
    public virtual IHtmlContent Button(string text, State state, string onClick = null, object htmlAttributes = null)
    {
        string stateCss = GetButtonCssClass(state);

        var builder = new FluentTagBuilder("button")
            .MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes))
            .MergeAttribute("type", "button")
            .AddCssClass(stateCss)
            .SetInnerHtml(text);

        if (!string.IsNullOrEmpty(onClick))
        {
            builder.MergeAttribute("onclick", onClick);
        }

        return new HtmlString(builder.ToString());
    }

    /// <summary>
    /// Returns a <c>button</c> with <c>type</c> <c>submit</c>, text <paramref name="text"/>, and the CSS class from <see cref="GetButtonCssClass"/>.
    /// Merges <paramref name="htmlAttributes"/>.
    /// </summary>
    /// <param name="text">The button text.</param>
    /// <param name="state">The visual state passed to <see cref="GetButtonCssClass"/>.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The submit button.</returns>
    /// <remarks>
    /// An attribute that <paramref name="htmlAttributes"/> already supplies is left unchanged.
    /// </remarks>
    public virtual IHtmlContent SubmitButton(string text, State state, object htmlAttributes = null)
    {
        string stateCss = GetButtonCssClass(state);

        var builder = new FluentTagBuilder("button")
            .MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes))
            .MergeAttribute("type", "submit")
            .AddCssClass(stateCss)
            .SetInnerHtml(text);

        return new HtmlString(builder.ToString());
    }

    #endregion General

    #region Special

    /// <inheritdoc/>
    public abstract IAccordionProvider AccordionProvider { get; }

    /// <inheritdoc/>
    public abstract IModalProvider ModalProvider { get; }

    /// <inheritdoc/>
    public abstract IPanelProvider PanelProvider { get; }

    /// <inheritdoc/>
    public abstract ITabsProvider TabsProvider { get; }

    #endregion Special

    #endregion IExtensoUIProvider Members

    /// <summary>
    /// Returns the CSS class for a button or link in the specified <paramref name="state"/>.
    /// </summary>
    /// <param name="state">The visual state to map.</param>
    /// <returns>The CSS class string for <paramref name="state"/>.</returns>
    protected abstract string GetButtonCssClass(State state);
}
