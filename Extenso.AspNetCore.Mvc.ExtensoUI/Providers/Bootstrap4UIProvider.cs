using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

/// <summary>
/// Renders Extenso UI components with Bootstrap 4 markup.
/// </summary>
public class Bootstrap4UIProvider : BaseUIProvider
{
    private IAccordionProvider accordionProvider;
    private IModalProvider modalProvider;
    private IPanelProvider panelProvider;
    private ITabsProvider tabsProvider;

    #region IExtensoUIProvider Members

    #region General

    /// <inheritdoc/>
    public override IHtmlContent ActionLink(IHtmlHelper html, string text, State state, string actionName, string controllerName, object routeValues = null, object htmlAttributes = null)
    {
        string stateCss = GetButtonCssClass(state);

        var builder = new FluentTagBuilder("a")
            .MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes))
            .MergeAttribute("href", Internal.UrlHelper.Action(actionName, controllerName, routeValues))
            .AddCssClass(stateCss)
            .SetInnerHtml(text);

        return new HtmlString(builder.ToString());
    }

    /// <inheritdoc/>
    public override IHtmlContent Button(string text, State state, string onClick = null, object htmlAttributes = null)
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

    /// <inheritdoc/>
    public override IHtmlContent SubmitButton(string text, State state, object htmlAttributes = null)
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

    /// <summary>
    /// Gets the <see cref="Bootstrap4AccordionProvider"/> that writes accordion markup.
    /// </summary>
    public override IAccordionProvider AccordionProvider => accordionProvider ??= new Bootstrap4AccordionProvider();

    /// <summary>
    /// Gets the <see cref="Bootstrap4ModalProvider"/> that writes modal markup.
    /// </summary>
    public override IModalProvider ModalProvider => modalProvider ??= new Bootstrap4ModalProvider();

    /// <summary>
    /// Gets the <see cref="Bootstrap4PanelProvider"/> that writes panel markup.
    /// </summary>
    public override IPanelProvider PanelProvider => panelProvider ??= new Bootstrap4PanelProvider();

    /// <summary>
    /// Gets the <see cref="Bootstrap4TabsProvider"/> that writes tab markup.
    /// </summary>
    public override ITabsProvider TabsProvider => tabsProvider ??= new Bootstrap4TabsProvider();

    #endregion Special

    #endregion IExtensoUIProvider Members

    /// <summary>
    /// Returns the Bootstrap 4 button classes for <paramref name="state"/>.
    /// </summary>
    /// <param name="state">The visual state to map.</param>
    /// <returns>
    /// <c>btn btn-danger</c> for <see cref="State.Danger"/>,
    /// <c>btn btn-secondary</c> for <see cref="State.Default"/>,
    /// <c>btn btn-info</c> for <see cref="State.Info"/>,
    /// <c>btn btn-dark</c> for <see cref="State.Inverse"/>,
    /// <c>btn btn-primary</c> for <see cref="State.Primary"/>,
    /// <c>btn btn-success</c> for <see cref="State.Success"/>,
    /// <c>btn btn-warning</c> for <see cref="State.Warning"/>,
    /// and <c>btn btn-secondary</c> for any other value.
    /// </returns>
    protected override string GetButtonCssClass(State state) => state switch
    {
        State.Danger => "btn btn-danger",
        State.Default => "btn btn-secondary",
        State.Info => "btn btn-info",
        State.Inverse => "btn btn-dark",
        State.Primary => "btn btn-primary",
        State.Success => "btn btn-success",
        State.Warning => "btn btn-warning",
        _ => "btn btn-secondary",
    };
}
