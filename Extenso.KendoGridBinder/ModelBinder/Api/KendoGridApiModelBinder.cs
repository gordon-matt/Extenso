using System.Collections.Specialized;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.WebUtilities;

// ReSharper disable once CheckNamespace
namespace Extenso.KendoGridBinder.ModelBinder.Api;

/// <summary>
/// Binds a <see cref="KendoGridApiRequest"/> by reading the HTTP request body.
/// </summary>
public class KendoGridApiModelBinder : IModelBinder
{
    /// <summary>
    /// Reads the request body and assigns the parsed <see cref="KendoGridApiRequest"/> to <see cref="ModelBindingContext.Model"/>.
    /// </summary>
    /// <param name="bindingContext">The binding context whose request body is read.</param>
    /// <returns>A task that completes when the body has been read and <see cref="ModelBindingContext.Model"/> has been assigned.</returns>
    /// <remarks>
    /// The body is parsed as the JSON <see cref="Extenso.KendoGridBinder.Containers.Json.GridRequest"/> shape.
    /// When that parse fails, the same text is parsed as a Kendo query string.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bindingContext"/> is <see langword="null"/>.</exception>
    public async Task BindModelAsync(ModelBindingContext bindingContext)
    {
        if (bindingContext == null)
        {
            throw new ArgumentNullException(nameof(bindingContext));
        }

        var reader = new StreamReader(bindingContext.HttpContext.Request.Body);
        string content = await reader.ReadToEndAsync();

        try
        {
            // Try to parse as Json
            bindingContext.Model = GridHelper.Parse(content);
        }
        catch (Exception)
        {
            // Parse the QueryString
            var queryString = new NameValueCollection();
            foreach (var entry in QueryHelpers.ParseQuery(content))
            {
                string key = entry.Key;
                string value = entry.Value.ToArray().FirstOrDefault();
                queryString.Add(key, value);
            }
            bindingContext.Model = GridHelper.Parse<KendoGridApiRequest>(queryString);
        }
    }
}