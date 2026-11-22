namespace Extenso.Windows.Forms.Wizard;

/// <summary>
/// Specifies where the current page sits in a <see cref="WizardPageCollection"/>.
/// </summary>
public enum WizardPageLocation
{
    /// <summary>
    /// The current page has the smallest key in the collection.
    /// </summary>
    Start,
    /// <summary>
    /// The current page has neither the smallest nor the largest key in the collection.
    /// </summary>
    Middle,
    /// <summary>
    /// The current page has the largest key in the collection.
    /// </summary>
    End
}
