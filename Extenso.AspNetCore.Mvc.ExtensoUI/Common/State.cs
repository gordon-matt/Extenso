namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Selects the visual emphasis a UI provider applies to a button, link, or panel.
/// </summary>
public enum State : byte
{
    /// <summary>
    /// Selects the provider's neutral emphasis.
    /// </summary>
    Default,
    /// <summary>
    /// Selects the provider's primary emphasis.
    /// </summary>
    Primary,
    /// <summary>
    /// Selects the provider's informational emphasis.
    /// </summary>
    Info,
    /// <summary>
    /// Selects the provider's success emphasis.
    /// </summary>
    Success,
    /// <summary>
    /// Selects the provider's warning emphasis.
    /// </summary>
    Warning,
    /// <summary>
    /// Selects the provider's danger emphasis.
    /// </summary>
    Danger,
    /// <summary>
    /// Selects the provider's inverse emphasis.
    /// </summary>
    Inverse
}
