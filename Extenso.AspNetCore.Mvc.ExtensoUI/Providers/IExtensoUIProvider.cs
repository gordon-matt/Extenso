using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

/// <summary>
/// Supplies button and link markup and the providers that write accordions, modals, panels, and tabs for one UI library.
/// </summary>
public interface IExtensoUIProvider
{
    /// <summary>
    /// Returns the JavaScript the provider has queued for its components.
    /// </summary>
    /// <returns>The queued script content.</returns>
    IHtmlContent RenderScripts();

    #region General

    /// <summary>
    /// Returns an anchor for the specified action, styled for <paramref name="state"/>.
    /// </summary>
    /// <param name="html">The view HTML helper.</param>
    /// <param name="text">The link text.</param>
    /// <param name="state">The visual state that selects the link's CSS class.</param>
    /// <param name="actionName">The name of the target action.</param>
    /// <param name="controllerName">The name of the target controller.</param>
    /// <param name="routeValues">The route values for the URL, or <see langword="null"/>.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the anchor, or <see langword="null"/>.</param>
    /// <returns>The anchor element.</returns>
    IHtmlContent ActionLink(IHtmlHelper html, string text, State state, string actionName, string controllerName, object routeValues = null, object htmlAttributes = null);

    /// <summary>
    /// Returns a button styled for <paramref name="state"/>.
    /// </summary>
    /// <param name="text">The button text.</param>
    /// <param name="state">The visual state that selects the button's CSS class.</param>
    /// <param name="onClick">The script for the <c>onclick</c> attribute, or <see langword="null"/> to omit that attribute.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The button element.</returns>
    IHtmlContent Button(string text, State state, string onClick = null, object htmlAttributes = null);

    /// <summary>
    /// Returns a submit button styled for <paramref name="state"/>.
    /// </summary>
    /// <param name="text">The button text.</param>
    /// <param name="state">The visual state that selects the button's CSS class.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The submit button.</returns>
    IHtmlContent SubmitButton(string text, State state, object htmlAttributes = null);

    #endregion General

    #region Special

    /// <summary>
    /// Gets the provider that writes accordion markup.
    /// </summary>
    IAccordionProvider AccordionProvider { get; }

    /// <summary>
    /// Gets the provider that writes modal markup.
    /// </summary>
    IModalProvider ModalProvider { get; }

    /// <summary>
    /// Gets the provider that writes panel markup.
    /// </summary>
    IPanelProvider PanelProvider { get; }

    /// <summary>
    /// Gets the provider that writes tab markup.
    /// </summary>
    ITabsProvider TabsProvider { get; }

    #endregion Special
}
