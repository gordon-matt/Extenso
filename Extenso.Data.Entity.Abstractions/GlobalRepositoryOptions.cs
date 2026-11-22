namespace Extenso.Data.Entity;

/// <summary>
/// Settings that apply to every repository query.
/// </summary>
public static class GlobalRepositoryOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether repository queries include the call site as a tag.
    /// </summary>
    /// <remarks>
    /// The default is <see langword="true"/>.
    /// A query is tagged with <see cref="SearchOptions{TEntity}.CallSiteTag"/> only when this property and <see cref="SearchOptions{TEntity}.TagWithCallSite"/> are both <see langword="true"/>.
    /// </remarks>
    public static bool TagWithCallSite { get; set; } = true;
}
