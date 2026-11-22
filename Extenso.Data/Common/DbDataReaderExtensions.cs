using System.Data.Common;

namespace Extenso.Data.Common;

/// <summary>
/// Provides extension methods that read nullable scalar values from a <see cref="DbDataReader"/>.
/// </summary>
/// <remarks>
/// Each method returns <see langword="null"/> when the value is <see langword="null"/> or <see cref="DBNull.Value"/>.
/// Otherwise the value is converted to the method's CLR type. The <c>ordinal</c> argument is the zero-based column index.
/// </remarks>
public static class DbDataReaderExtensions
{
    extension(DbDataReader reader)
    {
        /// <summary>
        /// Gets the <see cref="bool"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public bool? GetBooleanNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToBoolean(value);
        }

        /// <summary>
        /// Gets the <see cref="byte"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public byte? GetByteNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToByte(value);
        }

        /// <summary>
        /// Gets the <see cref="char"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public char? GetCharNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToChar(value);
        }

        /// <summary>
        /// Gets the <see cref="DateTime"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public DateTime? GetDateTimeNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : value.ConvertTo<DateTime>();
        }

        /// <summary>
        /// Gets the <see cref="decimal"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public decimal? GetDecimalNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToDecimal(value);
        }

        /// <summary>
        /// Gets the <see cref="double"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public double? GetDoubleNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToDouble(value);
        }

        /// <summary>
        /// Gets the <see cref="float"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public float? GetFloatNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToSingle(value);
        }

        /// <summary>
        /// Gets the <see cref="Guid"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>
        /// The value parsed with <see cref="Guid(string)"/>, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.
        /// </returns>
        public Guid? GetGuidNullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : new Guid(value.ToString());
        }

        /// <summary>
        /// Gets the <see cref="short"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public short? GetInt16Nullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToInt16(value);
        }

        /// <summary>
        /// Gets the <see cref="int"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public int? GetInt32Nullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToInt32(value);
        }

        /// <summary>
        /// Gets the <see cref="long"/> at <paramref name="ordinal"/>, or <see langword="null"/> when the column is null.
        /// </summary>
        /// <param name="ordinal">The zero-based column ordinal.</param>
        /// <returns>The converted value, or <see langword="null"/> when the column is <see langword="null"/> or <see cref="DBNull.Value"/>.</returns>
        public long? GetInt64Nullable(int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value is null || value == DBNull.Value ? null : Convert.ToInt64(value);
        }
    }
}