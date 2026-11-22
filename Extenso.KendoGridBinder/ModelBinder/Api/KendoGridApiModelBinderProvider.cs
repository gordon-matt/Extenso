using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

// ReSharper disable once CheckNamespace
namespace Extenso.KendoGridBinder.ModelBinder.Api;

/// <summary>
/// Supplies <see cref="KendoGridApiModelBinder"/> for action parameters of type <see cref="KendoGridApiRequest"/>.
/// </summary>
public class KendoGridApiModelBinderProvider : IModelBinderProvider
{
    /// <summary>
    /// Returns a binder that uses <see cref="KendoGridApiModelBinder"/> when the model type is <see cref="KendoGridApiRequest"/>.
    /// </summary>
    /// <param name="context">The provider context that identifies the model type.</param>
    /// <returns>A binder for <see cref="KendoGridApiRequest"/>, or <see langword="null"/> when the model type is something else.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="context"/> is <see langword="null"/>.</exception>
    public IModelBinder GetBinder(ModelBinderProviderContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        return context.Metadata.ModelType == typeof(KendoGridApiRequest) ? new BinderTypeModelBinder(typeof(KendoGridApiModelBinder)) : (IModelBinder)null;
    }
}