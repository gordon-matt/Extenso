using System.Data.Common;

namespace Extenso.Data.Common;

/// <summary>
/// Provides extension methods that normalize null parameter values to <see cref="DBNull.Value"/>.
/// </summary>
public static class DbParameterCollectionExtensions
{
    extension(DbParameterCollection parameters)
    {
        /// <summary>
        /// Replaces a <see langword="null"/> <see cref="DbParameter.Value"/> with <see cref="DBNull.Value"/> on every parameter.
        /// </summary>
        /// <remarks>ADO.NET treats a <see langword="null"/> value as an unset parameter. Database nulls must be <see cref="DBNull.Value"/>.</remarks>
        public void EnsureDbNulls()
        {
            foreach (DbParameter p in parameters)
            {
                p.Value ??= DBNull.Value;
            }
        }
    }
    extension(IEnumerable<DbParameter> parameters)
    {
        /// <summary>
        /// Replaces a <see langword="null"/> <see cref="DbParameter.Value"/> with <see cref="DBNull.Value"/> on every parameter.
        /// </summary>
        /// <remarks>ADO.NET treats a <see langword="null"/> value as an unset parameter. Database nulls must be <see cref="DBNull.Value"/>.</remarks>
        public void EnsureDbNulls()
        {
            foreach (var p in parameters)
            {
                p.Value ??= DBNull.Value;
            }
        }
    }
}