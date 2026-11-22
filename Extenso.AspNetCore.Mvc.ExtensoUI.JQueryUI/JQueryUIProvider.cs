using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.JQueryUI;

/// <summary>
/// Renders accordions, tabs, dialogs, and panels with jQuery UI markup.
/// </summary>
/// <remarks>
/// <see cref="GetButtonCssClass"/> returns <c>k-primary k-button</c> for <see cref="State.Primary"/> and <c>k-button</c> for every other <see cref="State"/>.
/// </remarks>
public class JQueryUIProvider : BaseUIProvider
{
    private IAccordionProvider accordionProvider;
    private IModalProvider modalProvider;
    private IPanelProvider panelProvider;
    private ITabsProvider tabsProvider;

    #region IExtensoUIProvider Members

    /// <summary>
    /// Gets the <see cref="JQueryUIAccordionProvider"/> that writes accordion markup.
    /// </summary>
    public override IAccordionProvider AccordionProvider => accordionProvider ??= new JQueryUIAccordionProvider(this);

    /// <summary>
    /// Gets the <see cref="JQueryUIModalProvider"/> that writes modal markup.
    /// </summary>
    public override IModalProvider ModalProvider => modalProvider ??= new JQueryUIModalProvider(this);

    /// <summary>
    /// Gets the <see cref="JQueryUIPanelProvider"/> that writes panel markup.
    /// </summary>
    public override IPanelProvider PanelProvider => panelProvider ??= new JQueryUIPanelProvider();

    /// <summary>
    /// Gets the <see cref="JQueryUITabsProvider"/> that writes tab markup.
    /// </summary>
    public override ITabsProvider TabsProvider => tabsProvider ??= new JQueryUITabsProvider(this);

    #endregion IExtensoUIProvider Members

    /// <summary>
    /// Returns the button classes for <paramref name="state"/>.
    /// </summary>
    /// <param name="state">The visual state to map.</param>
    /// <returns><c>k-primary k-button</c> for <see cref="State.Primary"/>, and <c>k-button</c> for every other value.</returns>
    protected override string GetButtonCssClass(State state) => state switch
    {
        State.Primary => "k-primary k-button",
        _ => "k-button",
    };
}
