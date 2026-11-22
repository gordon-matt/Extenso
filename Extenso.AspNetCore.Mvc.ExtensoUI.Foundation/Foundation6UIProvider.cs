using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Foundation;

/// <summary>
/// Renders Extenso UI components with Foundation 6 markup.
/// </summary>
public class Foundation6UIProvider : BaseUIProvider
{
    private IAccordionProvider accordionProvider;
    private IModalProvider modalProvider;
    private IPanelProvider panelProvider;
    private ITabsProvider tabsProvider;

    #region IExtensoUIProvider Members

    /// <summary>
    /// Gets the <see cref="FoundationAccordionProvider"/> that writes accordion markup.
    /// </summary>
    public override IAccordionProvider AccordionProvider => accordionProvider ??= new FoundationAccordionProvider();

    /// <summary>
    /// Gets the <see cref="FoundationModalProvider"/> that writes modal markup.
    /// </summary>
    public override IModalProvider ModalProvider => modalProvider ??= new FoundationModalProvider(this);

    /// <summary>
    /// Gets the <see cref="FoundationPanelProvider"/> that writes panel markup.
    /// </summary>
    public override IPanelProvider PanelProvider => panelProvider ??= new FoundationPanelProvider();

    /// <summary>
    /// Gets the <see cref="FoundationTabsProvider"/> that writes tab markup.
    /// </summary>
    public override ITabsProvider TabsProvider => tabsProvider ??= new FoundationTabsProvider();

    #endregion IExtensoUIProvider Members

    /// <summary>
    /// Returns the Foundation 6 button classes for <paramref name="state"/>.
    /// </summary>
    /// <param name="state">The visual state to map.</param>
    /// <returns>
    /// <c>button alert</c> for <see cref="State.Danger"/>,
    /// <c>button secondary</c> for <see cref="State.Default"/> and <see cref="State.Inverse"/>,
    /// <c>button primary</c> for <see cref="State.Info"/> and <see cref="State.Primary"/>,
    /// <c>button success</c> for <see cref="State.Success"/>,
    /// <c>button warning</c> for <see cref="State.Warning"/>,
    /// and <c>button</c> for any other value.
    /// </returns>
    protected override string GetButtonCssClass(State state) => state switch
    {
        State.Danger => "button alert",
        State.Default => "button secondary",
        State.Info => "button primary",
        State.Inverse => "button secondary",
        State.Primary => "button primary",
        State.Success => "button success",
        State.Warning => "button warning",
        _ => "button",
    };
}
