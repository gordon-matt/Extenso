using System.Data.Common;

namespace Extenso.Data.Entity;

/// <summary>
/// Supplies the timeout, transaction, and cancellation settings for one repository operation.
/// </summary>
public class ContextOptions
{
    /// <summary>
    /// Gets or sets the command timeout, in seconds, applied to the context for the operation.
    /// </summary>
    /// <remarks>A <see langword="null"/> value leaves the context timeout unchanged.</remarks>
    public int? CommandTimeout { get; set; }

    /// <summary>
    /// Gets or sets a transaction to enlist the operation's context in.
    /// </summary>
    /// <remarks>A <see langword="null"/> value does not enlist a transaction.</remarks>
    public DbTransaction Transaction { get; set; }

    /// <summary>
    /// Gets or sets the token that asynchronous repository operations pass through to Entity Framework.
    /// </summary>
    /// <remarks>
    /// <para>The default value is <see cref="CancellationToken.None"/>.</para>
    /// <para>Synchronous operations ignore this token. A stream uses the token passed to that method instead. A primary-key lookup has no <see cref="ContextOptions"/> argument, so it does not use this token either.</para>
    /// </remarks>
    public CancellationToken CancellationToken { get; set; } = default;

    /// <summary>
    /// Creates options that carry <paramref name="cancellationToken"/>.
    /// </summary>
    /// <param name="cancellationToken">The token that asynchronous repository operations pass through to Entity Framework.</param>
    /// <returns>A new <see cref="ContextOptions"/> whose <see cref="CancellationToken"/> is <paramref name="cancellationToken"/>.</returns>
    public static ContextOptions ForCancellationToken(CancellationToken cancellationToken) => new() { CancellationToken = cancellationToken };
}
