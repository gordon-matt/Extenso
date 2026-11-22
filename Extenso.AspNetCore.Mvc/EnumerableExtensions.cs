using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc;

/// <summary>
/// Provides extension methods that build <see cref="SelectList"/> and <see cref="MultiSelectList"/> instances from sequences.
/// </summary>
public static class EnumerableExtensions
{
    extension(IEnumerable<string> source)
    {
        /// <summary>
        /// Creates a <see cref="SelectList"/> that uses each string as both the option value and the display text.
        /// </summary>
        /// <returns>A <see cref="SelectList"/> built from this sequence.</returns>
        public SelectList ToSelectList() => source.ToSelectList(x => x, x => x);
    }

    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Creates a <see cref="SelectList"/> from this sequence.
        /// </summary>
        /// <param name="valueFieldSelector">Selects the option value. The result is converted with <see cref="Convert.ToString(object)"/>.</param>
        /// <param name="textFieldSelector">Selects the display text.</param>
        /// <returns>A <see cref="SelectList"/> whose items come from this sequence.</returns>
        public SelectList ToSelectList(Func<T, object> valueFieldSelector, Func<T, string> textFieldSelector)
        {
            var values = from T item in source
                         select new
                         {
                             ValueField = Convert.ToString(valueFieldSelector(item)),
                             TextField = textFieldSelector(item)
                         };
            return new SelectList(values, "ValueField", "TextField");
        }

        /// <summary>
        /// Creates a <see cref="SelectList"/> from this sequence and inserts an empty option when <paramref name="emptyText"/> is not <see langword="null"/>.
        /// </summary>
        /// <param name="valueFieldSelector">Selects the option value. The result is converted with <see cref="Convert.ToString(object)"/>.</param>
        /// <param name="textFieldSelector">Selects the display text.</param>
        /// <param name="emptyText">
        /// The display text of an option inserted at the start with an empty value.
        /// An empty string is inserted. <see langword="null"/> inserts nothing.
        /// </param>
        /// <returns>A <see cref="SelectList"/> whose items come from this sequence.</returns>
        public SelectList ToSelectList(Func<T, object> valueFieldSelector, Func<T, string> textFieldSelector, string emptyText)
        {
            var values = (from T item in source
                          select new
                          {
                              ValueField = Convert.ToString(valueFieldSelector(item)),
                              TextField = textFieldSelector(item)
                          }).ToList();

            if (emptyText != null) // we don't check for empty, because empty string can be valid for emptyText value.
            {
                values.Insert(0, new { ValueField = string.Empty, TextField = emptyText });
            }

            return new SelectList(values, "ValueField", "TextField");
        }

        /// <summary>
        /// Creates a <see cref="SelectList"/> from this sequence and marks <paramref name="selectedValue"/> as selected.
        /// </summary>
        /// <param name="valueFieldSelector">Selects the option value. The result is converted with <see cref="Convert.ToString(object)"/>.</param>
        /// <param name="textFieldSelector">Selects the display text.</param>
        /// <param name="selectedValue">The option value to select. It is compared with the converted option values.</param>
        /// <returns>A <see cref="SelectList"/> whose items come from this sequence.</returns>
        public SelectList ToSelectList(Func<T, object> valueFieldSelector, Func<T, string> textFieldSelector, object selectedValue)
        {
            var values = from T item in source
                         select new
                         {
                             ValueField = Convert.ToString(valueFieldSelector(item)),
                             TextField = textFieldSelector(item)
                         };
            return new SelectList(values, "ValueField", "TextField", selectedValue);
        }

        /// <summary>
        /// Creates a <see cref="SelectList"/> from this sequence, marks <paramref name="selectedValue"/> as selected, and inserts an empty option when <paramref name="emptyText"/> is not <see langword="null"/>.
        /// </summary>
        /// <param name="valueFieldSelector">Selects the option value. The result is converted with <see cref="Convert.ToString(object)"/>.</param>
        /// <param name="textFieldSelector">Selects the display text.</param>
        /// <param name="selectedValue">The option value to select. It is compared with the converted option values.</param>
        /// <param name="emptyText">
        /// The display text of an option inserted at the start with an empty value.
        /// An empty string is inserted. <see langword="null"/> inserts nothing.
        /// </param>
        /// <returns>A <see cref="SelectList"/> whose items come from this sequence.</returns>
        public SelectList ToSelectList(Func<T, object> valueFieldSelector, Func<T, string> textFieldSelector, object selectedValue, string emptyText)
        {
            var values = (from T item in source
                          select new
                          {
                              ValueField = Convert.ToString(valueFieldSelector(item)),
                              TextField = textFieldSelector(item)
                          }).ToList();

            if (emptyText != null) // we don't check for empty, because empty string can be valid for emptyText value.
            {
                values.Insert(0, new { ValueField = string.Empty, TextField = emptyText });
            }
            return new SelectList(values, "ValueField", "TextField", selectedValue);
        }

        /// <summary>
        /// Creates a <see cref="MultiSelectList"/> from this sequence and marks <paramref name="selectedValues"/> as selected.
        /// </summary>
        /// <typeparam name="TValue">The type of the selected values.</typeparam>
        /// <param name="valueFieldSelector">Selects the option value. The result is converted with <see cref="Convert.ToString(object)"/>.</param>
        /// <param name="textFieldSelector">Selects the display text.</param>
        /// <param name="selectedValues">The option values to select.</param>
        /// <param name="emptyText">
        /// The display text of an option inserted at the start with an empty value.
        /// An empty string is inserted. <see langword="null"/> inserts nothing.
        /// </param>
        /// <returns>A <see cref="MultiSelectList"/> whose items come from this sequence.</returns>
        public MultiSelectList ToMultiSelectList<TValue>(
            Func<T, object> valueFieldSelector,
            Func<T, string> textFieldSelector,
            IEnumerable<TValue> selectedValues,
            string emptyText = null)
        {
            var values = (from T item in source
                          select new
                          {
                              ValueField = Convert.ToString(valueFieldSelector(item)),
                              TextField = textFieldSelector(item)
                          }).ToList();

            if (emptyText != null) // we don't check for empty, because empty string can be valid for emptyText value.
            {
                values.Insert(0, new { ValueField = string.Empty, TextField = emptyText });
            }

            return new MultiSelectList(values, "ValueField", "TextField", selectedValues);
        }
    }
}