using System.Collections.Specialized;
using Extenso.KendoGridBinder.Containers.Json;
using Extenso.KendoGridBinder.Extensions;
using Extenso.KendoGridBinder.ModelBinder.Api;
using Newtonsoft.Json;

namespace Extenso.KendoGridBinder.ModelBinder;

/// <summary>
/// Builds a Kendo UI grid request from a query string or from a JSON body.
/// </summary>
public static class GridHelper
{
    /// <summary>
    /// Reads paging, filter, sort, group, and aggregate values from a Kendo query string.
    /// </summary>
    /// <typeparam name="T">The request type to create. It must have a public parameterless constructor.</typeparam>
    /// <param name="queryString">The Kendo query or form values, including take, skip, page, and pageSize.</param>
    /// <returns>A new <typeparamref name="T"/> with those values set. <see cref="KendoGridBaseRequest.Logic"/> is left unset.</returns>
    public static T Parse<T>(NameValueCollection queryString) where T : KendoGridBaseRequest, new() => new()
    {
        Take = queryString.GetQueryValue("take", (int?)null),
        Page = queryString.GetQueryValue("page", (int?)null),
        Skip = queryString.GetQueryValue("skip", (int?)null),
        PageSize = queryString.GetQueryValue("pageSize", (int?)null),

        FilterObjectWrapper = FilterHelper.Parse(queryString),
        GroupObjects = GroupHelper.Parse(queryString),
        AggregateObjects = AggregateHelper.Parse(queryString),
        SortObjects = SortHelper.Parse(queryString)
    };

    /// <summary>
    /// Deserializes a Kendo grid JSON body into an API request.
    /// </summary>
    /// <param name="jsonRequest">The JSON for a <see cref="GridRequest"/>, including take, skip, page, pagesize, logic, filter, sort, group, and aggregate.</param>
    /// <returns>A <see cref="KendoGridApiRequest"/> with the paging and logic copied and the filter, sort, group, and aggregate collections mapped.</returns>
    public static KendoGridApiRequest Parse(string jsonRequest)
    {
        var kendoJsonRequest = JsonConvert.DeserializeObject<GridRequest>(jsonRequest);

        return new KendoGridApiRequest
        {
            Take = kendoJsonRequest.Take,
            Page = kendoJsonRequest.Page,
            PageSize = kendoJsonRequest.PageSize,
            Skip = kendoJsonRequest.Skip,
            Logic = kendoJsonRequest.Logic,
            GroupObjects = GroupHelper.Map(kendoJsonRequest.Groups),
            AggregateObjects = AggregateHelper.Map(kendoJsonRequest.AggregateObjects),
            FilterObjectWrapper = FilterHelper.MapRootFilter(kendoJsonRequest.Filter),
            SortObjects = SortHelper.Map(kendoJsonRequest.Sort)
        };
    }
}