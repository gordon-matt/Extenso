using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.KendoUI;

/// <summary>
/// Renders Kendo UI accordions, tabs, and modals, and Bootstrap 3 panels.
/// </summary>
public class KendoBootstrap3UIProvider : Bootstrap3UIProvider
{
    private IAccordionProvider accordionProvider;
    private IModalProvider modalProvider;
    private ITabsProvider tabsProvider;

    #region IExtensoUIProvider Members

    /// <summary>
    /// Gets the <see cref="KendoUIAccordionProvider"/> that writes accordion markup.
    /// </summary>
    public override IAccordionProvider AccordionProvider => accordionProvider ??= new KendoUIAccordionProvider(this);

    /// <summary>
    /// Gets the <see cref="KendoUIModalProvider"/> that writes modal markup.
    /// </summary>
    public override IModalProvider ModalProvider => modalProvider ??= new KendoUIModalProvider(this);

    /// <summary>
    /// Gets the <see cref="KendoUITabsProvider"/> that writes tab markup.
    /// </summary>
    public override ITabsProvider TabsProvider => tabsProvider ??= new KendoUITabsProvider(this);

    #endregion IExtensoUIProvider Members

    /// <summary>
    /// Returns the Kendo UI button classes for <paramref name="state"/>.
    /// </summary>
    /// <param name="state">The visual state to map.</param>
    /// <returns><c>k-primary k-button</c> for <see cref="State.Primary"/>, and <c>k-button</c> for every other value.</returns>
    protected override string GetButtonCssClass(State state) => state switch
    {
        State.Primary => "k-primary k-button",
        _ => "k-button",
    };
}
