using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Provides access to Extenso UI builders from a view.
/// </summary>
public static class HtmlHelperExtensions
{
    extension<TModel>(IHtmlHelper<TModel> html)
    {
        /// <summary>
        /// Creates an <see cref="ExtensoUI{TModel}"/> for the current view.
        /// </summary>
        /// <param name="provider">The provider to use, or <see langword="null"/> to select one from <see cref="ExtensoUISettings"/>.</param>
        /// <returns>The UI helper bound to this view.</returns>
        /// <remarks>
        /// When <paramref name="provider"/> is <see langword="null"/>, the current route area selects a provider from <see cref="ExtensoUISettings.AreaUIProviders"/>. When the area has no provider, the helper uses <see cref="ExtensoUISettings.DefaultAdminProvider"/>.
        /// </remarks>
        public ExtensoUI<TModel> ExtensoUI(IExtensoUIProvider provider = null)
        {
            if (provider != null)
            {
                return new ExtensoUI<TModel>(html, provider);
            }

            string areaName = (string)html.ViewContext.RouteData.DataTokens["area"];
            return !string.IsNullOrEmpty(areaName) && ExtensoUISettings.AreaUIProviders.ContainsKey(areaName)
                ? new ExtensoUI<TModel>(html, ExtensoUISettings.AreaUIProviders[areaName])
                : new ExtensoUI<TModel>(html);
        }
    }

    extension(IDictionary<string, object> htmlAttributes)
    {
        internal void EnsureCssClass(string className) => htmlAttributes.EnsureHtmlAttribute("class", className, false);

        internal void EnsureHtmlAttribute(string key, string value, bool replaceExisting = true)
        {
            if (htmlAttributes.ContainsKey(key))
            {
                if (replaceExisting)
                {
                    htmlAttributes[key] = value;
                }
                else
                {
                    htmlAttributes[key] += $" {value}";
                }
            }
            else
            {
                htmlAttributes.Add(key, value);
            }
        }
    }
}
