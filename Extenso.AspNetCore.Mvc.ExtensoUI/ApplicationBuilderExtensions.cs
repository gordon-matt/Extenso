using Extenso.AspNetCore.Mvc.ExtensoUI.Providers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Registers Extenso UI on the application pipeline.
/// </summary>
public static class ApplicationBuilderExtensions
{
    extension(IApplicationBuilder app)
    {
        /// <summary>
        /// Creates a <typeparamref name="TProvider"/> and stores that instance as both default providers.
        /// </summary>
        /// <typeparam name="TProvider">The provider type to construct. It must derive from <see cref="BaseUIProvider"/> and have a public parameterless constructor.</typeparam>
        /// <remarks>
        /// Also stores an <see cref="IUrlHelper"/> from the application's <see cref="IUrlHelperFactory"/> so action links can be generated. Existing area registrations are cleared.
        /// </remarks>
        /// <exception cref="InvalidOperationException"><see cref="IUrlHelperFactory"/> is not registered in the application services.</exception>
        public void UseExtensoUI<TProvider>()
            where TProvider : BaseUIProvider, new()
        {
            var actionContext = new ActionContext(
                new DefaultHttpContext { RequestServices = app.ApplicationServices },
                new RouteData(),
                new ActionDescriptor());

            var urlHelperFactory = app.ApplicationServices.GetRequiredService<IUrlHelperFactory>();
            Internal.UrlHelper = urlHelperFactory.GetUrlHelper(actionContext);

            var provider = new TProvider();
            ExtensoUISettings.Init(provider, provider);
        }
    }
}
