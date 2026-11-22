using System.Linq.Expressions;
using System.Reflection;

namespace Extenso.KendoGridBinder.Extensions;

/// <summary>
/// Provides extension methods that retype a <see cref="LambdaExpression"/> as <see cref="Expression{TDelegate}"/>.
/// </summary>
public static class LambdaExpressionExtensions
{
    extension(LambdaExpression expression)
    {
        /// <summary>
        /// Returns this lambda as <see cref="Expression{TDelegate}"/> of <typeparamref name="T"/> and <typeparamref name="TProperty"/>.
        /// </summary>
        /// <typeparam name="T">The type of the lambda parameter the caller expects.</typeparam>
        /// <typeparam name="TProperty">The type the body should return.</typeparam>
        /// <returns>
        /// The same body and parameters when the body is a reference type.
        /// When the body is a value type, a conversion to <typeparamref name="TProperty"/> is inserted.
        /// </returns>
        public Expression<Func<T, TProperty>> ToTypedExpression<T, TProperty>()
        {
            var propertyType = expression.Body.Type;

            return !propertyType.GetTypeInfo().IsValueType
                ? Expression.Lambda<Func<T, TProperty>>(expression.Body, expression.Parameters)
                : Expression.Lambda<Func<T, TProperty>>(Expression.Convert(expression.Body, typeof(TProperty)), expression.Parameters);
        }

        /// <summary>
        /// Returns this lambda as a function of <typeparamref name="T"/> that returns <see cref="object"/>.
        /// </summary>
        /// <typeparam name="T">The type of the lambda parameter the caller expects.</typeparam>
        /// <returns>The retyped lambda. A value-type body is boxed.</returns>
        public Expression<Func<T, object>> ToTypedExpression<T>() => expression.ToTypedExpression<T, object>();
    }
}