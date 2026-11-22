namespace Extenso;

/// <summary>
/// Provides a set of static methods for querying and manipulating instances of <see cref="char"/>.
/// </summary>
public static class CharExtensions
{
    extension(char source)
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="string"/> class to the value indicated by a specified Unicode character repeated a specified number of times.
        /// </summary>
        /// <param name="count">The number of times c occurs.</param>
        /// <returns>A <see cref="string"/> consisting of the specified Unicode character repeated the specified number of times.</returns>
        public string Repeat(int count) => new(source, count);
    }
}