using Microsoft.AspNetCore.Mvc;

// ReSharper disable once CheckNamespace
namespace Extenso.KendoGridBinder.ModelBinder.Mvc;

/// <summary>
/// A Kendo UI grid request bound from an MVC query string or form post by <see cref="KendoGridMvcModelBinder"/>.
/// Paging, filtering, sorting, grouping, and aggregates are the members inherited from <see cref="KendoGridBaseRequest"/>.
/// </summary>
[ModelBinder(BinderType = typeof(KendoGridMvcModelBinder))]
public class KendoGridMvcRequest : KendoGridBaseRequest
{
}