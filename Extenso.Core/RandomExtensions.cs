using System.Drawing;

namespace Extenso;

/// <summary>
/// Provides a set of static methods for querying and manipulating instances of <see cref="Random"/>. Some of these can be useful for generating "dummy" data.
/// </summary>
public static class RandomExtensions
{
    extension(Random source)
    {
        /// <summary>
        /// Returns a random <see cref="bool"/>.
        /// </summary>
        /// <returns>A random <see cref="bool"/>.</returns>
        public bool NextBoolean() => source.Next(byte.MinValue, byte.MaxValue) > (byte.MaxValue / 2);

        /// <summary>
        /// Returns a random <see cref="Color"/>.
        /// </summary>
        /// <param name="includeAlphaChannel">If true, a random value will also be generated for the alpha channel.</param>
        /// <returns>A color whose red, green, and blue channels are random. The alpha channel is random when <paramref name="includeAlphaChannel"/> is <see langword="true"/>, and opaque otherwise.</returns>
        public Color NextColor(bool includeAlphaChannel = false) => includeAlphaChannel
            ? Color.FromArgb(source.Next(0, 255), source.Next(0, 255), source.Next(0, 255), source.Next(0, 255))
            : Color.FromArgb(source.Next(0, 255), source.Next(0, 255), source.Next(0, 255));

        /// <summary>
        /// Returns a random <see cref="DateTime"/> between <see cref="DateTime.MinValue"/> and <see cref="DateTime.MaxValue"/>.
        /// </summary>
        /// <returns>A random date and time. The year is 1 through 9998, the month is 1 through 11, the day is 1 through 27, the hour is 0 through 22, and the minute and second are 0 through 58.</returns>
        public DateTime NextDateTime() => NextDateTime(source, DateTime.MinValue.Year, DateTime.MaxValue.Year);

        /// <summary>
        /// Returns a random <see cref="DateTime"/> between the specified years.
        /// </summary>
        /// <param name="minYear">The inclusive lower bound for the year.</param>
        /// <param name="maxYear">The exclusive upper bound for the year.</param>
        /// <returns>A random date and time. The month is 1 through 11, the day is 1 through 27, the hour is 0 through 22, and the minute and second are 0 through 58.</returns>
        public DateTime NextDateTime(int minYear, int maxYear)
        {
            int year = source.Next(minYear, maxYear);
            int month = source.Next(1, 12);
            int day = source.Next(1, 28);
            int hour = source.Next(0, 23);
            int minute = source.Next(0, 59);
            int second = source.Next(0, 59);

            return new DateTime(year, month, day, hour, minute, second);
        }

        /// <summary>
        /// Returns a random element from the given sequence.
        /// </summary>
        /// <typeparam name="T">The type of the elements in <paramref name="collection"/>.</typeparam>
        /// <param name="collection">A collection from which to randomly select an object.</param>
        /// <returns>A randomly selected object from the given <see cref="IEnumerable{T}"/>.</returns>
        /// <remarks>The last element is never selected. The method throws <see cref="ArgumentOutOfRangeException"/> when <paramref name="collection"/> contains fewer than two elements.</remarks>
        public T NextFrom<T>(IEnumerable<T> collection)
        {
            int count = collection.Count();
            return collection.ElementAt(source.Next(0, count - 1));
        }
    }
}