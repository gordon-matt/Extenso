using Microsoft.AspNetCore.Mvc;

// ReSharper disable once CheckNamespace
namespace Extenso.KendoGridBinder.ModelBinder.Api;

/// <summary>
/// A Kendo UI grid request bound from an API request body by <see cref="KendoGridApiModelBinder"/>.
/// Paging, filtering, sorting, grouping, and aggregates are the members inherited from <see cref="KendoGridBaseRequest"/>.
/// </summary>
[ModelBinder(BinderType = typeof(KendoGridApiModelBinder))]
public class KendoGridApiRequest : KendoGridBaseRequest
{
}