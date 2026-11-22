using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Stores the UI providers used when a view does not supply one.
/// </summary>
public static class ExtensoUISettings
{
    /// <summary>
    /// Replaces the stored providers with <paramref name="defaultAdminProvider"/> and <paramref name="defaultFrontendProvider"/> and clears area registrations.
    /// </summary>
    /// <param name="defaultAdminProvider">The provider used when no area provider matches.</param>
    /// <param name="defaultFrontendProvider">The frontend provider to store.</param>
    public static void Init(
        IExtensoUIProvider defaultAdminProvider,
        IExtensoUIProvider defaultFrontendProvider)
    {
        AreaUIProviders = [];
        DefaultAdminProvider = defaultAdminProvider;
        DefaultFrontendProvider = defaultFrontendProvider;
    }

    /// <summary>
    /// Gets the providers registered for MVC areas.
    /// </summary>
    /// <remarks>
    /// The dictionary is <see langword="null"/> until <see cref="Init"/> runs. <see cref="RegisterAreaUIProvider"/> does not replace a provider already registered for the same area.
    /// </remarks>
    public static Dictionary<string, IExtensoUIProvider> AreaUIProviders { get; private set; }

    /// <summary>
    /// Gets the provider used when no area-specific provider matches.
    /// </summary>
    public static IExtensoUIProvider DefaultAdminProvider { get; private set; }

    /// <summary>
    /// Gets the frontend provider supplied to <see cref="Init"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="ExtensoUI{TModel}"/> and <see cref="HtmlHelperExtensions"/> fall back to <see cref="DefaultAdminProvider"/>.
    /// </remarks>
    public static IExtensoUIProvider DefaultFrontendProvider { get; private set; }

    /// <summary>
    /// Registers <paramref name="provider"/> for <paramref name="area"/> when that area has no provider yet.
    /// </summary>
    /// <param name="area">The MVC area name.</param>
    /// <param name="provider">The provider to use for the area.</param>
    /// <remarks>
    /// Call <see cref="Init"/> before registering areas. A second registration for the same <paramref name="area"/> is ignored.
    /// </remarks>
    public static void RegisterAreaUIProvider(string area, IExtensoUIProvider provider)
    {
        if (!AreaUIProviders.ContainsKey(area))
        {
            AreaUIProviders.Add(area, provider);
        }
    }
}
