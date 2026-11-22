using System.Reflection;

namespace Extenso.KendoGridBinder.Extensions;

/// <summary>
/// Provides extension methods that read and write instance fields, including non-public fields, through reflection.
/// </summary>
public static class ReflectionHelper
{
    extension(object obj)
    {
        /// <summary>
        /// Gets the value of an instance field, searching this object's type and its base types.
        /// </summary>
        /// <param name="fieldName">The name of the instance field. Public and non-public fields are both visible.</param>
        /// <returns>The current value of the field, which may be <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">The object is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">No instance field named <paramref name="fieldName"/> exists on the type or its base types.</exception>
        public object GetFieldValue(string fieldName)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            var objType = obj.GetType();
            var fieldInfo = GetFieldInfo(objType, fieldName);
            return fieldInfo == null
                ? throw new ArgumentOutOfRangeException(nameof(fieldName), $"Couldn't find field {fieldName} in type {objType.FullName}")
                : fieldInfo.GetValue(obj);
        }

        /// <summary>
        /// Sets the value of an instance field, searching this object's type and its base types.
        /// </summary>
        /// <param name="fieldName">The name of the instance field. Public and non-public fields are both visible.</param>
        /// <param name="val">The value to assign. <see langword="null"/> is stored when the field accepts it.</param>
        /// <exception cref="ArgumentNullException">The object is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">No instance field named <paramref name="fieldName"/> exists on the type or its base types.</exception>
        public void SetFieldValue(string fieldName, object val)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            var objType = obj.GetType();
            var fieldInfo = GetFieldInfo(objType, fieldName);

            if (fieldInfo == null)
                throw new ArgumentOutOfRangeException(nameof(fieldName), $"Couldn't find field {fieldName} in type {objType.FullName}");

            fieldInfo.SetValue(obj, val);
        }
    }

    private static FieldInfo GetFieldInfo(Type type, string fieldName)
    {
        FieldInfo fieldInfo;
        do
        {
            fieldInfo = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            type = type.GetTypeInfo().BaseType;
        }
        while (fieldInfo == null && type != null);

        return fieldInfo;
    }
}