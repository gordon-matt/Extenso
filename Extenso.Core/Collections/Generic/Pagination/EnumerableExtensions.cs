namespace Extenso.Collections.Generic;

/// <summary>
/// Provides a set of extension methods for objects inheriting from or otherwise related to <see cref="IPagedCollection{T}"/>
/// </summary>
public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Creates an <see cref="IPagedCollection{T}"/> from an <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="pageIndex">The one-based page to select. The stored <see cref="IPagedCollection.PageIndex"/> is this value minus one.</param>
        /// <param name="pageSize">The number of items per page. Must not be zero, because the page count divides by it.</param>
        /// <param name="itemCount">The total number of items in the original sequence. This value is stored as <see cref="IPagedCollection.ItemCount"/> and is not counted from this sequence.</param>
        /// <returns>A <see cref="PagedList{T}"/> that contains every element of this sequence.</returns>
        public IPagedCollection<T> ToPagedList(int pageIndex, int pageSize, int itemCount) =>
            new PagedList<T>(source, pageIndex - 1, pageSize, itemCount);
    }
}