using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;

namespace Extenso.AspNetCore.Mvc.Rendering;

// Based on: https://ppolyzos.com/2016/09/09/asp-net-core-render-view-to-string/
/// <summary>
/// Renders a Razor view to a string outside the normal action result pipeline.
/// </summary>
public interface IRazorViewRenderService
{
    /// <summary>
    /// Renders the named view to a string.
    /// </summary>
    /// <param name="viewName">The view name passed to the Razor view engine.</param>
    /// <param name="model">The model assigned to the view data, or <see langword="null"/>.</param>
    /// <param name="routeData">Route data for the synthetic <see cref="ActionContext"/>. <see langword="null"/> uses an empty <see cref="RouteData"/>.</param>
    /// <param name="useActionContext">
    /// <see langword="true"/> to locate the view with <see cref="IRazorViewEngine"/> <c>FindView</c>.
    /// <see langword="false"/> to load it with <c>GetView</c>, using <paramref name="viewName"/> as both the executing file path and the view path.
    /// </param>
    /// <returns>A task whose result is the rendered markup.</returns>
    Task<string> RenderToStringAsync(string viewName, object model = null, RouteData routeData = null, bool useActionContext = false);
}

/// <summary>
/// Renders a Razor view to a string using <see cref="IRazorViewEngine"/> and the current HTTP context when one is available.
/// </summary>
public class RazorViewRenderService : IRazorViewRenderService
{
    private readonly IHttpContextAccessor httpContextAccessor;
    private readonly IServiceProvider serviceProvider;
    private readonly IRazorViewEngine razorViewEngine;
    private readonly ITempDataProvider tempDataProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="RazorViewRenderService"/> class.
    /// </summary>
    /// <param name="httpContextAccessor">The accessor for the current HTTP context. When it is <see langword="null"/>, rendering uses a <see cref="DefaultHttpContext"/> whose request services are <paramref name="serviceProvider"/>.</param>
    /// <param name="serviceProvider">The request services used when no HTTP context is available.</param>
    /// <param name="razorViewEngine">The engine that locates and renders the view.</param>
    /// <param name="tempDataProvider">The provider used to create the view's <see cref="ITempDataDictionary"/>.</param>
    public RazorViewRenderService(
        IHttpContextAccessor httpContextAccessor,
        IServiceProvider serviceProvider,
        IRazorViewEngine razorViewEngine,
        ITempDataProvider tempDataProvider)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.serviceProvider = serviceProvider;
        this.razorViewEngine = razorViewEngine;
        this.tempDataProvider = tempDataProvider;
    }

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException">No view matches <paramref name="viewName"/>.</exception>
    public async Task<string> RenderToStringAsync(string viewName, object model = null, RouteData routeData = null, bool useActionContext = false)
    {
        var actionContext = new ActionContext(
            httpContextAccessor == null ? new DefaultHttpContext { RequestServices = serviceProvider } : httpContextAccessor.HttpContext,
            routeData ?? new RouteData(),
            new ActionDescriptor());

        using var stringWriter = new StringWriter();
        var viewResult = useActionContext
            ? razorViewEngine.FindView(actionContext, viewName, false)
            : razorViewEngine.GetView(viewName, viewName, false);
        if (viewResult.View == null)
        {
            throw new ArgumentNullException("View", $"{viewName} does not match any available view");
        }

        var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
        {
            Model = model
        };

        var viewContext = new ViewContext(
            actionContext,
            viewResult.View,
            viewDictionary,
            new TempDataDictionary(actionContext.HttpContext, tempDataProvider),
            stringWriter,
            new HtmlHelperOptions()
        );

        await viewResult.View.RenderAsync(viewContext);
        return stringWriter.ToString();
    }
}