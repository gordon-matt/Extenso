using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Extenso.Data.Entity;

/// <summary>
/// Filter, include, ordering, paging, and tagging settings for a repository query.
/// </summary>
/// <typeparam name="TEntity">The entity type the filter, include, and ordering expressions are written against.</typeparam>
/// <remarks>These options also carry the timeout, transaction, and cancellation settings inherited from <see cref="ContextOptions"/>.</remarks>
public class SearchOptions<TEntity> : ContextOptions
    where TEntity : class
{
    private readonly string filePath;
    private readonly int lineNumber;

    /// <summary>
    /// Initializes a new instance of the <see cref="SearchOptions{TEntity}"/> class and records the call site used for query tagging.
    /// </summary>
    /// <param name="filePath">The source file of the caller. The compiler supplies this value.</param>
    /// <param name="lineNumber">The line number of the caller. The compiler supplies this value.</param>
    public SearchOptions([CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0)
    {
        this.filePath = filePath;
        this.lineNumber = lineNumber;
    }

    /// <summary>
    /// Gets or sets the filter applied to the query.
    /// </summary>
    /// <remarks>A <see langword="null"/> value adds no filter from this property. Repositories still apply mandatory filters unless <see cref="IgnoreMandatoryFilters"/> is <see langword="true"/>.</remarks>
    public Expression<Func<TEntity, bool>> Query { get; set; }

    /// <summary>
    /// Gets or sets a function that includes related data in the query.
    /// </summary>
    /// <remarks>
    /// A <see langword="null"/> value includes nothing.
    /// When this function is set and <see cref="SplitQuery"/> is <see langword="true"/>, the query is split into separate database queries.
    /// </remarks>
    public Expression<Func<IQueryable<TEntity>, IQueryable<TEntity>>> Include { get; set; }

    /// <summary>
    /// Gets or sets a function that orders the query after the filter is applied.
    /// </summary>
    /// <remarks>A <see langword="null"/> value leaves the database order unchanged.</remarks>
    public Expression<Func<IQueryable<TEntity>, IQueryable<TEntity>>> OrderBy { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of items taken when paging is applied.
    /// </summary>
    /// <remarks>
    /// Paging is applied only when this value and <see cref="PageNumber"/> are both greater than zero.
    /// The query then skips (<see cref="PageNumber"/> - 1) times this value and takes this many items.
    /// <see cref="IReadOnlyRepository{TEntity}.FindOne(SearchOptions{TEntity})"/> does not page.
    /// </remarks>
    public int PageSize { get; set; }

    /// <summary>
    /// Gets or sets the one-based page selected when paging is applied.
    /// </summary>
    /// <remarks>
    /// <para>Paging is applied only when this value and <see cref="PageSize"/> are both greater than zero.</para>
    /// <para>The page index on a paged find result is this value minus one when this value is greater than zero. When this value is not greater than zero, the query is not paged and that page index is 1.</para>
    /// </remarks>
    public int PageNumber { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a query that includes related data is split into separate database queries.
    /// </summary>
    /// <remarks>This is applied only when <see cref="Include"/> is not <see langword="null"/>. The default is <see langword="false"/>.</remarks>
    public bool SplitQuery { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the query is tagged with <see cref="CallSiteTag"/>.
    /// </summary>
    /// <remarks>The default is <see langword="true"/>. The tag is added only when this property and <see cref="GlobalRepositoryOptions.TagWithCallSite"/> are both <see langword="true"/>.</remarks>
    public bool TagWithCallSite { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="MandatoryFilters"/> is skipped.
    /// </summary>
    /// <remarks>The default is <see langword="false"/>, which passes <see cref="MandatoryFilters"/> to the repository's mandatory-filter hook.</remarks>
    public bool IgnoreMandatoryFilters { get; set; }

    /// <summary>
    /// Gets or sets the named values passed to a derived repository's mandatory-filter hook.
    /// </summary>
    /// <remarks>The default is an empty dictionary. The base repositories return the query filter unchanged and do not read these values.</remarks>
    public Dictionary<string, object> MandatoryFilters { get; set; } = [];

    /// <summary>
    /// Gets or sets extra tags applied to the query.
    /// </summary>
    /// <remarks>Each value is added as a query tag. A <see langword="null"/> or empty sequence adds no tags.</remarks>
    public IEnumerable<string> Tags { get; set; }

    /// <summary>
    /// Gets the call site recorded by the constructor, in the form <c>File: {path}:{line}</c>.
    /// </summary>
    public string CallSiteTag => $"File: {filePath}:{lineNumber}";
}
