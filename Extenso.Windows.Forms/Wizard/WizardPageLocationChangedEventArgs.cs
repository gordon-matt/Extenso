namespace Extenso.Windows.Forms.Wizard;

/// <summary>
/// Provides the previous and current page keys when the current page in a <see cref="WizardPageCollection"/> changes.
/// </summary>
public class WizardPageLocationChangedEventArgs
{
    /// <summary>
    /// Gets or sets the key of the page that is now current.
    /// </summary>
    public int PageIndex { get; set; }

    /// <summary>
    /// Gets or sets the location of the page that is now current.
    /// </summary>
    public WizardPageLocation PageLocation { get; set; }

    /// <summary>
    /// Gets or sets the key of the page that was current before the change. The value is -1 when there was no current page.
    /// </summary>
    public int PreviousPageIndex { get; set; }
}
