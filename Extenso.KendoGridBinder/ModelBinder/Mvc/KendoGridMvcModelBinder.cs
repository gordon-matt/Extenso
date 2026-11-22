using System.Collections.Specialized;
using Extenso.KendoGridBinder.Extensions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;

// ReSharper disable once CheckNamespace
namespace Extenso.KendoGridBinder.ModelBinder.Mvc;

/// <summary>
/// Binds a <see cref="KendoGridMvcRequest"/> from the current HTTP query string or form.
/// </summary>
public class KendoGridMvcModelBinder : IModelBinder
{
    /// <summary>
    /// Reads take, skip, page, pageSize, filter, sort, group, and aggregate values and stores a successful <see cref="KendoGridMvcRequest"/>.
    /// </summary>
    /// <param name="bindingContext">The binding context for the current request.</param>
    /// <returns>A completed task. The parsed request is <see cref="ModelBindingResult.Success(object)"/> on <paramref name="bindingContext"/>.</returns>
    /// <remarks>A POST with a form content type is read from the form. Every other request is read from the query string.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bindingContext"/> is <see langword="null"/>.</exception>
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        if (bindingContext == null)
        {
            throw new ArgumentNullException(nameof(bindingContext));
        }

        bool isForm = bindingContext.HttpContext.Request.HasFormContentType &&
                      bindingContext.HttpContext.Request.Method.ToUpper() == "POST";

        var collection = isForm ?
            bindingContext.HttpContext.Request.Form :
            bindingContext.HttpContext.Request.Query as IEnumerable<KeyValuePair<string, StringValues>>;

        var queryString = new NameValueCollection();
        foreach (var entry in collection)
        {
            string key = entry.Key;
            string value = entry.Value.ToArray().FirstOrDefault();
            queryString.Add(key, value);
        }

        var kendoGridRequest = new KendoGridMvcRequest
        {
            Take = queryString.GetQueryValue("take", (int?)null),
            Page = queryString.GetQueryValue("page", (int?)null),
            Skip = queryString.GetQueryValue("skip", (int?)null),
            PageSize = queryString.GetQueryValue("pageSize", (int?)null),

            FilterObjectWrapper = FilterHelper.Parse(queryString),
            GroupObjects = GroupHelper.Parse(queryString),
            AggregateObjects = AggregateHelper.Parse(queryString),
            SortObjects = SortHelper.Parse(queryString),
        };

        bindingContext.Result = ModelBindingResult.Success(kendoGridRequest);

        return Task.CompletedTask;
    }
}