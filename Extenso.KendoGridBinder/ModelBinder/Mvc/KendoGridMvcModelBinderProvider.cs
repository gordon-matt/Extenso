using Microsoft.AspNetCore.Mvc.ModelBinding;

// ReSharper disable once CheckNamespace
namespace Extenso.KendoGridBinder.ModelBinder.Mvc;

/// <summary>
/// Supplies <see cref="KendoGridMvcModelBinder"/> for action parameters of type <see cref="KendoGridMvcRequest"/>.
/// </summary>
public class KendoGridMvcModelBinderProvider : IModelBinderProvider
{
    /// <summary>
    /// Returns <see cref="KendoGridMvcModelBinder"/> when the model type is <see cref="KendoGridMvcRequest"/>.
    /// </summary>
    /// <param name="context">The provider context that identifies the model type.</param>
    /// <returns>A <see cref="KendoGridMvcModelBinder"/>, or <see langword="null"/> when the model type is something else.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="context"/> is <see langword="null"/>.</exception>
    public IModelBinder GetBinder(ModelBinderProviderContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        return context.Metadata.ModelType == typeof(KendoGridMvcRequest) ? new KendoGridMvcModelBinder() : (IModelBinder)null;
    }
}