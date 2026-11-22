namespace Extenso.Windows.Forms.Wizard;

/// <summary>
/// Defines a page that <see cref="WizardHost"/> can display.
/// </summary>
public interface IWizardPage
{
    /// <summary>
    /// Gets the control that the host places in its content area for this page.
    /// </summary>
    UserControl Content { get; }

    /// <summary>
    /// Loads the page state into <see cref="Content"/> when the page becomes current.
    /// </summary>
    void Load();

    /// <summary>
    /// Saves the page state.
    /// </summary>
    /// <remarks>
    /// The host calls this on the page being left whenever the current page changes, and on the last page when the wizard finishes.
    /// </remarks>
    void Save();

    /// <summary>
    /// Cancels edits made on the page.
    /// </summary>
    void Cancel();

    /// <summary>
    /// Gets a value indicating whether the page is busy.
    /// </summary>
    bool IsBusy { get; }

    /// <summary>
    /// Gets a value indicating whether the user may leave the page by moving forward or finishing.
    /// </summary>
    /// <remarks>
    /// When this is <see langword="false"/>, <see cref="WizardHost"/> shows <see cref="ValidationMessage"/> and stays on the page.
    /// Moving backward does not check this property.
    /// </remarks>
    bool PageValid { get; }

    /// <summary>
    /// Gets the message <see cref="WizardHost"/> shows when <see cref="PageValid"/> is <see langword="false"/>.
    /// </summary>
    string ValidationMessage { get; }
}
