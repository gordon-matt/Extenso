using System.Collections.Specialized;

namespace Extenso.KendoGridBinder.Extensions;

/// <summary>
/// Provides extension methods for reading Kendo query-string values from a <see cref="NameValueCollection"/>.
/// </summary>
public static class NameValueCollectionExtensions
{
    extension(NameValueCollection source)
    {
        /// <summary>
        /// Copies the collection into a dictionary of keys and values.
        /// </summary>
        /// <returns>
        /// A dictionary whose keys are the collection keys and whose values come from <see cref="NameValueCollection.Get(string)"/>,
        /// or <see langword="null"/> when the collection is <see langword="null"/>.
        /// </returns>
        public Dictionary<string, string> ToDictionary() => source
            ?.Cast<string>()
            .Select(s => new { Key = s, Value = source.Get(s) })
            .ToDictionary(p => p.Key, p => p.Value);

        /// <summary>
        /// Reads the query value for <paramref name="key"/> and converts it to <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to convert the stored text to. A nullable type uses its underlying type.</typeparam>
        /// <param name="key">The query key to read.</param>
        /// <param name="defaultValue">The value returned when <paramref name="key"/> is missing or the stored text is <see langword="null"/> or empty.</param>
        /// <returns><paramref name="defaultValue"/> when the entry is missing, <see langword="null"/>, or empty; otherwise the converted value.</returns>
        public T GetQueryValue<T>(string key, T defaultValue = default)
        {
            string stringValue = source[key];

            return !string.IsNullOrEmpty(stringValue)
                ? (T)TypeExtensions.ChangeType(stringValue, typeof(T))
                : defaultValue;
        }
    }
}