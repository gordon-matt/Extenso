using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Renders accordions, tabs, panels, modals, and buttons through an <see cref="IExtensoUIProvider"/>.
/// </summary>
/// <typeparam name="TModel">The type of the view model.</typeparam>
public class ExtensoUI<TModel>
{
    private readonly IHtmlHelper<TModel> html;
    private readonly IExtensoUIProvider provider;

    internal ExtensoUI(IHtmlHelper<TModel> html, IExtensoUIProvider provider = null)
    {
        this.html = html;
        this.provider = provider ?? ExtensoUISettings.DefaultAdminProvider;
    }

    /// <summary>
    /// Returns the script content queued by the active provider.
    /// </summary>
    /// <returns>The provider's script content.</returns>
    public IHtmlContent RenderScripts() => provider.RenderScripts();

    #region Accordion

    /// <summary>
    /// Assigns the active provider to <paramref name="accordion"/> and returns a builder that writes it.
    /// </summary>
    /// <param name="accordion">The accordion to render.</param>
    /// <returns>The builder that writes the closing markup when disposed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="accordion"/> is <see langword="null"/>.</exception>
    public AccordionBuilder<TModel> Begin(Accordion accordion)
    {
        if (accordion == null)
        {
            throw new ArgumentNullException(nameof(accordion));
        }

        accordion.Provider = provider;
        return new AccordionBuilder<TModel>(html, accordion);
    }

    #endregion Accordion

    #region Buttons

    /// <summary>
    /// Returns a button that opens the modal identified by <paramref name="modalId"/>.
    /// </summary>
    /// <param name="modalId">The identifier of the modal to open.</param>
    /// <param name="text">The button text.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The launch button from the active <see cref="IModalProvider"/>.</returns>
    public IHtmlContent ModalLaunchButton(string modalId, string text, object htmlAttributes = null) => provider.ModalProvider.ModalLaunchButton(modalId, text, htmlAttributes);

    /// <summary>
    /// Returns an anchor for the specified action, styled for <paramref name="state"/>.
    /// </summary>
    /// <param name="text">The link text.</param>
    /// <param name="state">The visual state that selects the link's CSS class.</param>
    /// <param name="actionName">The name of the target action.</param>
    /// <param name="controllerName">The name of the target controller.</param>
    /// <param name="routeValues">The route values for the URL, or <see langword="null"/>.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the anchor, or <see langword="null"/>.</param>
    /// <returns>The anchor from the active provider.</returns>
    public IHtmlContent ActionLink(string text, State state, string actionName, string controllerName, object routeValues = null, object htmlAttributes = null) => provider.ActionLink(html, text, state, actionName, controllerName, routeValues, htmlAttributes);

    /// <summary>
    /// Returns a button styled for <paramref name="state"/>.
    /// </summary>
    /// <param name="text">The button text.</param>
    /// <param name="state">The visual state that selects the button's CSS class.</param>
    /// <param name="onClick">The script for the <c>onclick</c> attribute, or <see langword="null"/> to omit that attribute.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The button from the active provider.</returns>
    public IHtmlContent Button(string text, State state, string onClick = null, object htmlAttributes = null) => provider.Button(text, state, onClick, htmlAttributes);

    /// <summary>
    /// Returns a submit button styled for <paramref name="state"/>.
    /// </summary>
    /// <param name="text">The button text.</param>
    /// <param name="state">The visual state that selects the button's CSS class.</param>
    /// <param name="htmlAttributes">Additional HTML attributes for the button, or <see langword="null"/>.</param>
    /// <returns>The submit button from the active provider.</returns>
    public IHtmlContent SubmitButton(string text, State state, object htmlAttributes = null) => provider.SubmitButton(text, state, htmlAttributes);

    #endregion Buttons

    #region Modal (Dialog)

    /// <summary>
    /// Assigns the active provider to <paramref name="modal"/> and returns a builder that writes it.
    /// </summary>
    /// <param name="modal">The modal to render.</param>
    /// <returns>The builder that writes the closing markup when disposed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="modal"/> is <see langword="null"/>.</exception>
    public ModalBuilder<TModel> Begin(Modal modal)
    {
        if (modal == null)
        {
            throw new ArgumentNullException(nameof(modal));
        }

        modal.Provider = provider;
        return new ModalBuilder<TModel>(html, modal);
    }

    #endregion Modal (Dialog)

    #region Panel

    /// <summary>
    /// Assigns the active provider to <paramref name="panel"/> and returns a builder that writes it.
    /// </summary>
    /// <param name="panel">The panel to render.</param>
    /// <returns>The builder that writes the closing markup when disposed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="panel"/> is <see langword="null"/>.</exception>
    public PanelBuilder<TModel> Begin(Panel panel)
    {
        if (panel == null)
        {
            throw new ArgumentNullException(nameof(panel));
        }

        panel.Provider = provider;
        return new PanelBuilder<TModel>(html, panel);
    }

    #endregion Panel

    #region Tabs

    /// <summary>
    /// Assigns the active provider to <paramref name="tabs"/> and returns a builder that writes it.
    /// </summary>
    /// <param name="tabs">The tab set to render.</param>
    /// <returns>The builder that writes the closing markup when disposed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="tabs"/> is <see langword="null"/>.</exception>
    public TabsBuilder<TModel> Begin(Tabs tabs)
    {
        if (tabs == null)
        {
            throw new ArgumentNullException(nameof(tabs));
        }

        tabs.Provider = provider;
        return new TabsBuilder<TModel>(html, tabs);
    }

    #endregion Tabs
}
