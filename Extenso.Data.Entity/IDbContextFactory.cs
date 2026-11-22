using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// Creates the <see cref="DbContext"/> instances used by a repository.
/// </summary>
public interface IDbContextFactory
{
    /// <summary>
    /// Creates a context from this factory's configured options.
    /// </summary>
    /// <returns>A context for the repository to use and dispose.</returns>
    DbContext GetContext();

    /// <summary>
    /// Creates a context that uses <paramref name="connectionString"/>.
    /// </summary>
    /// <param name="connectionString">The connection string for the context.</param>
    /// <returns>A context for the repository to use and dispose.</returns>
    DbContext GetContext(string connectionString);
}
