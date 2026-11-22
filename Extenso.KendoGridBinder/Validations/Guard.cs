using System.Diagnostics;

namespace Extenso.KendoGridBinder.Validations;

/// <summary>
/// Checks argument values and throws when a caller passed null or an empty string.
/// </summary>
[DebuggerStepThrough]
public static class Guard
{
    /// <summary>
    /// Returns <paramref name="value"/> when it is not <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of <paramref name="value"/>.</typeparam>
    /// <param name="value">The argument value to check.</param>
    /// <param name="argumentName">The name reported by the exception when <paramref name="value"/> is <see langword="null"/>. That name is itself checked for null or white space.</param>
    /// <returns>The original <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>, or <paramref name="argumentName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="argumentName"/> is empty or contains only white-space characters.</exception>
    public static T NotNull<T>(T value, string argumentName)
    {
        if (value is null)
        {
            NotNullOrEmpty(argumentName, nameof(argumentName));

            throw new ArgumentNullException(argumentName);
        }

        return value;
    }

    /// <summary>
    /// Returns <paramref name="value"/> when it contains a non-white-space character.
    /// </summary>
    /// <param name="value">The argument value to check. The returned string is not trimmed.</param>
    /// <param name="argumentName">The name reported by the exception. This name is checked again before the exception for <paramref name="value"/> is thrown.</param>
    /// <returns>The original <paramref name="value"/>, including any surrounding white space, when the trimmed length is greater than zero.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="argumentName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> or <paramref name="argumentName"/> is empty or contains only white-space characters.</exception>
    public static string NotNullOrEmpty(string value, string argumentName)
    {
        Exception e = null;
        if (value is null)
        {
            e = new ArgumentNullException(argumentName);
        }
        else if (value.Trim().Length == 0)
        {
            e = new ArgumentException($"The string argument '{argumentName}' cannot be empty.");
        }

        if (e != null)
        {
            NotNullOrEmpty(argumentName, nameof(argumentName));

            throw e;
        }

        return value;
    }
}