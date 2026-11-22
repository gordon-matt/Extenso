using Microsoft.EntityFrameworkCore;

namespace Extenso.Data.Entity;

/// <summary>
/// Provides the <see cref="DbContext"/> used by an Entity Framework repository.
/// </summary>
public interface IEntityFrameworkRepository
{
    /// <summary>
    /// Creates a <see cref="DbContext"/> for an operation that needs direct database access.
    /// </summary>
    /// <param name="options">The command timeout and transaction to apply, or <see langword="null"/> to leave both unset.</param>
    /// <returns>The context. The caller disposes it.</returns>
    /// <remarks>
    /// <see cref="ContextOptions.CommandTimeout"/> and <see cref="ContextOptions.Transaction"/> are applied when they are set.
    /// <see cref="ContextOptions.CancellationToken"/> is not read here.
    /// </remarks>
    DbContext GetContext(ContextOptions options);
}
