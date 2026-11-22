namespace Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

/// <summary>
/// Renders Extenso UI components with Bootstrap 3 markup.
/// </summary>
public class Bootstrap3UIProvider : BaseUIProvider
{
    private IAccordionProvider accordionProvider;
    private IModalProvider modalProvider;
    private IPanelProvider panelProvider;
    private ITabsProvider tabsProvider;

    #region IExtensoUIProvider Members

    #region Special

    /// <summary>
    /// Gets the <see cref="Bootstrap3AccordionProvider"/> that writes accordion markup.
    /// </summary>
    public override IAccordionProvider AccordionProvider => accordionProvider ??= new Bootstrap3AccordionProvider();

    /// <summary>
    /// Gets the <see cref="Bootstrap3ModalProvider"/> that writes modal markup.
    /// </summary>
    public override IModalProvider ModalProvider => modalProvider ??= new Bootstrap3ModalProvider();

    /// <summary>
    /// Gets the <see cref="Bootstrap3PanelProvider"/> that writes panel markup.
    /// </summary>
    public override IPanelProvider PanelProvider => panelProvider ??= new Bootstrap3PanelProvider();

    /// <summary>
    /// Gets the <see cref="Bootstrap3TabsProvider"/> that writes tab markup.
    /// </summary>
    public override ITabsProvider TabsProvider => tabsProvider ??= new Bootstrap3TabsProvider();

    #endregion Special

    #endregion IExtensoUIProvider Members

    /// <summary>
    /// Returns the Bootstrap 3 button classes for <paramref name="state"/>.
    /// </summary>
    /// <param name="state">The visual state to map.</param>
    /// <returns>
    /// <c>btn btn-danger</c> for <see cref="State.Danger"/>,
    /// <c>btn btn-default</c> for <see cref="State.Default"/>,
    /// <c>btn btn-info</c> for <see cref="State.Info"/>,
    /// <c>btn btn-inverse</c> for <see cref="State.Inverse"/>,
    /// <c>btn btn-primary</c> for <see cref="State.Primary"/>,
    /// <c>btn btn-success</c> for <see cref="State.Success"/>,
    /// <c>btn btn-warning</c> for <see cref="State.Warning"/>,
    /// and <c>btn btn-default</c> for any other value.
    /// </returns>
    protected override string GetButtonCssClass(State state) => state switch
    {
        State.Danger => "btn btn-danger",
        State.Default => "btn btn-default",
        State.Info => "btn btn-info",
        State.Inverse => "btn btn-inverse",
        State.Primary => "btn btn-primary",
        State.Success => "btn btn-success",
        State.Warning => "btn btn-warning",
        _ => "btn btn-default",
    };
}
