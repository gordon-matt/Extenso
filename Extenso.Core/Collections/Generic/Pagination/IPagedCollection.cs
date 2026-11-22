using System.Collections;

namespace Extenso.Collections.Generic;

/// <summary>
/// Defines properties for paging through a collection.
/// </summary>
public interface IPagedCollection : IEnumerable
{
    /// <summary>
    /// Gets the index of the current page.
    /// </summary>
    int PageIndex { get; }

    /// <summary>
    /// Gets the number of items in one page.
    /// </summary>
    int PageSize { get; }

    /// <summary>
    /// Gets the total number of items represented by the collection, including items that are not on this page.
    /// </summary>
    int ItemCount { get; }

    /// <summary>
    /// Gets the number of pages.
    /// </summary>
    int PageCount { get; }

    /// <summary>
    /// Gets a value indicating whether a page precedes the current page. <see cref="PagedList{T}"/> returns <see langword="true"/> when <see cref="PageIndex"/> is greater than 1.
    /// </summary>
    bool HasPreviousPage { get; }

    /// <summary>
    /// Gets a value indicating whether a page follows the current page. <see cref="PagedList{T}"/> returns <see langword="true"/> when <see cref="PageIndex"/> is less than <see cref="PageCount"/>.
    /// </summary>
    bool HasNextPage { get; }
}

/// <summary>
/// A paged collection of <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the elements in the collection.</typeparam>
public interface IPagedCollection<T> : IPagedCollection, ICollection<T>
{
}