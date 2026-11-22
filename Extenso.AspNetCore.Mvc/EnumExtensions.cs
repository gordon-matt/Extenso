using System.Collections;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc;

/// <summary>
/// Provides methods that build a <see cref="SelectList"/> or <see cref="MultiSelectList"/> from an enumeration.
/// </summary>
public static class EnumExtensions
{
    extension(Type type)
    {
        /// <summary>
        /// Creates a <see cref="SelectList"/> from the constants of this enumeration type.
        /// </summary>
        /// <param name="selectedValue">The option value to select, or <see langword="null"/> to leave every option unselected.</param>
        /// <param name="emptyText">
        /// The display text of an option inserted at the start.
        /// Its value is an empty string when <paramref name="nameIsId"/> is <see langword="true"/>, and <c>-1</c> otherwise.
        /// <see langword="null"/> inserts nothing.
        /// </param>
        /// <param name="nameIsId">
        /// <see langword="true"/> to use the constant name as the option value.
        /// <see langword="false"/> to use the constant's underlying integer.
        /// </param>
        /// <returns>A <see cref="SelectList"/> ordered by each constant's <c>DisplayAttribute.Order</c>.</returns>
        /// <remarks>
        /// Display text comes from <c>DisplayAttribute.Name</c>, or from the constant name split into words.
        /// A constant whose display order is <c>-1</c> is omitted.
        /// </remarks>
        /// <exception cref="NotSupportedException">This type is not an enumeration.</exception>
        public SelectList ToSelectList(object selectedValue = null, string emptyText = null, bool nameIsId = false)
        {
            if (!type.GetTypeInfo().IsEnum)
            {
                throw new NotSupportedException("The type must be is enum type.");
            }

            var array = Enum.GetValues(type);

            var values = (from object e in array
                          select new
                          {
                              Id = nameIsId ? e.ToString() : e.ConvertTo<int>().ToString(),
                              Name = Extenso.EnumExtensions.GetDisplayName(e, out int order),
                              Order = order
                          }).ToList();

            values = values
                .Where(x => x.Order != -1)
                .OrderBy(x => x.Order)
                .ToList();

            if (emptyText != null)
            {
                values.Insert(0, new
                {
                    Id = nameIsId ? string.Empty : "-1",
                    Name = emptyText,
                    Order = -1
                });
            }

            return new SelectList(values, "Id", "Name", selectedValue);
        }

        /// <summary>
        /// Creates a <see cref="MultiSelectList"/> from the constants of this enumeration type.
        /// </summary>
        /// <param name="selectedValues">The option values to select, or <see langword="null"/> to leave every option unselected.</param>
        /// <param name="emptyText">
        /// The display text of an option inserted at the start.
        /// Its value is an empty string when <paramref name="nameIsId"/> is <see langword="true"/>, and <c>-1</c> otherwise.
        /// <see langword="null"/> inserts nothing.
        /// </param>
        /// <param name="nameIsId">
        /// <see langword="true"/> to use the constant name as the option value.
        /// <see langword="false"/> to use the constant's underlying integer.
        /// </param>
        /// <returns>A <see cref="MultiSelectList"/> ordered by each constant's <c>DisplayAttribute.Order</c>.</returns>
        /// <remarks>
        /// Display text comes from <c>DisplayAttribute.Name</c>, or from the constant name split into words.
        /// A constant whose display order is <c>-1</c> is omitted.
        /// </remarks>
        /// <exception cref="NotSupportedException">This type is not an enumeration.</exception>
        public MultiSelectList ToMultiSelectList(IEnumerable selectedValues = null, string emptyText = null, bool nameIsId = false)
        {
            if (!type.GetTypeInfo().IsEnum)
            {
                throw new NotSupportedException("The type must be is enum type.");
            }

            var array = Enum.GetValues(type);

            var values = (from object e in array
                          select new
                          {
                              Id = nameIsId ? e.ToString() : e.ConvertTo<int>().ToString(),
                              Name = Extenso.EnumExtensions.GetDisplayName(e, out int order),
                              Order = order
                          }).ToList();

            values = values
                .Where(x => x.Order != -1)
                .OrderBy(x => x.Order)
                .ToList();

            if (emptyText != null)
            {
                values.Insert(0, new
                {
                    Id = nameIsId ? string.Empty : "-1",
                    Name = emptyText,
                    Order = -1
                });
            }

            return new MultiSelectList(values, "Id", "Name", selectedValues);
        }
    }

    /// <summary>
    /// Creates a <see cref="SelectList"/> from the constants of <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The enumeration type.</typeparam>
    /// <param name="selectedValue">The option value to select, or <see langword="null"/> to leave every option unselected.</param>
    /// <param name="emptyText">
    /// The display text of an option inserted at the start.
    /// Its value is an empty string when <paramref name="nameIsId"/> is <see langword="true"/>, and <c>-1</c> otherwise.
    /// <see langword="null"/> inserts nothing.
    /// </param>
    /// <param name="nameIsId">
    /// <see langword="true"/> to use the constant name as the option value.
    /// <see langword="false"/> to use the constant's underlying integer.
    /// </param>
    /// <returns>A <see cref="SelectList"/> ordered by each constant's <c>DisplayAttribute.Order</c>.</returns>
    /// <remarks>
    /// Display text comes from <c>DisplayAttribute.Name</c>, or from the constant name split into words.
    /// A constant whose display order is <c>-1</c> is omitted.
    /// </remarks>
    /// <exception cref="NotSupportedException"><typeparamref name="T"/> is not an enumeration.</exception>
    public static SelectList ToSelectList<T>(object selectedValue = null, string emptyText = null, bool nameIsId = false) where T : struct
    {
        if (!typeof(T).GetTypeInfo().IsEnum)
        {
            throw new NotSupportedException("You must specify an enum type");
        }

        var values = (from T e in Extenso.EnumExtensions.GetValues<T>()
                      select new
                      {
                          Id = nameIsId ? e.ToString() : e.ConvertTo<int>().ToString(),
                          Name = Extenso.EnumExtensions.GetDisplayName(e, out int order),
                          Order = order
                      }).ToList();

        values = values
            .Where(x => x.Order != -1)
            .OrderBy(x => x.Order)
            .ToList();

        if (emptyText != null)
        {
            values.Insert(0, new
            {
                Id = nameIsId ? string.Empty : "-1",
                Name = emptyText,
                Order = -1
            });
        }

        return new SelectList(values, "Id", "Name", selectedValue);
    }

    /// <summary>
    /// Creates a <see cref="MultiSelectList"/> from the constants of <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The enumeration type.</typeparam>
    /// <param name="selectedValues">The option values to select, or <see langword="null"/> to leave every option unselected.</param>
    /// <param name="emptyText">
    /// The display text of an option inserted at the start.
    /// Its value is an empty string when <paramref name="nameIsId"/> is <see langword="true"/>, and <c>-1</c> otherwise.
    /// <see langword="null"/> inserts nothing.
    /// </param>
    /// <param name="nameIsId">
    /// <see langword="true"/> to use the constant name as the option value.
    /// <see langword="false"/> to use the constant's underlying integer.
    /// </param>
    /// <returns>A <see cref="MultiSelectList"/> ordered by each constant's <c>DisplayAttribute.Order</c>.</returns>
    /// <remarks>
    /// Display text comes from <c>DisplayAttribute.Name</c>, or from the constant name split into words.
    /// A constant whose display order is <c>-1</c> is omitted.
    /// </remarks>
    /// <exception cref="NotSupportedException"><typeparamref name="T"/> is not an enumeration.</exception>
    public static MultiSelectList ToMultiSelectList<T>(IEnumerable selectedValues = null, string emptyText = null, bool nameIsId = false) where T : struct
    {
        if (!typeof(T).GetTypeInfo().IsEnum)
        {
            throw new NotSupportedException("You must specify an enum type");
        }

        var values = (from T e in Extenso.EnumExtensions.GetValues<T>()
                      select new
                      {
                          Id = nameIsId ? e.ToString() : e.ConvertTo<int>().ToString(),
                          Name = Extenso.EnumExtensions.GetDisplayName(e, out int order),
                          Order = order
                      }).ToList();

        values = values
            .Where(x => x.Order != -1)
            .OrderBy(x => x.Order)
            .ToList();

        if (emptyText != null)
        {
            values.Insert(0, new
            {
                Id = nameIsId ? string.Empty : "-1",
                Name = emptyText,
                Order = -1
            });
        }

        return new MultiSelectList(values, "Id", "Name", selectedValues);
    }
}