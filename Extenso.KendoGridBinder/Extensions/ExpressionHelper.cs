using System.Linq.Expressions;
using System.Reflection;

namespace Extenso.KendoGridBinder.Extensions;

/// <summary>
/// Builds typed property lambdas from dotted member paths used by grid sorting.
/// </summary>
public static class ExpressionHelper
{
    /// <summary>
    /// Creates a lambda that reads the member at <paramref name="propertyPath"/>.
    /// </summary>
    /// <typeparam name="T">The type of the lambda parameter.</typeparam>
    /// <typeparam name="TProperty">The type the member is returned as.</typeparam>
    /// <param name="propertyPath">A dotted path of property names, such as Company.Name.</param>
    /// <returns>
    /// A lambda whose body is the property chain.
    /// A value-type member is converted to <typeparamref name="TProperty"/>; a reference-type member is returned as-is.
    /// </returns>
    /// <exception cref="ArgumentException">A segment of <paramref name="propertyPath"/> is not a property of the preceding type.</exception>
    public static Expression<Func<T, TProperty>> CreateTypedExpressionFromPath<T, TProperty>(string propertyPath)
    {
        var param = Expression.Parameter(typeof(T), "x");
        string[] parts = propertyPath.Split('.');
        var parent = parts.Aggregate<string, Expression>(param, Expression.Property);

        if (parent.Type.GetTypeInfo().IsValueType)
        {
            var converted = Expression.Convert(parent, typeof(TProperty));
            return Expression.Lambda<Func<T, TProperty>>(converted, param);
        }

        return Expression.Lambda<Func<T, TProperty>>(parent, param);
    }

    /// <summary>
    /// Creates a lambda that reads the member at <paramref name="propertyPath"/> as <see cref="object"/>.
    /// </summary>
    /// <typeparam name="T">The type of the lambda parameter.</typeparam>
    /// <param name="propertyPath">A dotted path of property names, such as Company.Name.</param>
    /// <returns>A lambda that returns the member. Value-type members are boxed.</returns>
    /// <exception cref="ArgumentException">A segment of <paramref name="propertyPath"/> is not a property of the preceding type.</exception>
    public static Expression<Func<T, object>> CreateTypedExpressionFromPath<T>(string propertyPath) => CreateTypedExpressionFromPath<T, object>(propertyPath);
}