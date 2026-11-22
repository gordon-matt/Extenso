namespace Extenso.Collections.Generic;

/// <summary>
/// Represents a <see cref="List{T}"/> which implements <see cref="IPagedCollection{T}"/>
/// </summary>
/// <typeparam name="T">The type of the elements in the list.</typeparam>
public class PagedList<T> : List<T>, IPagedCollection<T>
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of <see cref="PagedList{T}"/> that copies all items from source and calculates
    /// PageIndex, PageSize, ItemCount and PageCount from that.
    /// </summary>
    /// <param name="source">The <see cref="IEnumerable{T}"/> to create a <see cref="PagedList{T}"/> from.</param>
    public PagedList(IEnumerable<T> source)
    {
        AddRange(source);
        PageIndex = 1;
        PageSize = Count;
        ItemCount = Count;
        PageCount = 1;
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PagedList{T}"/> that copies all items from source, but where ItemCount
    /// is determined by the itemCount parameter. The source parameter need only contain those items for the given pageIndex.
    /// </summary>
    /// <param name="source">The <see cref="IEnumerable{T}"/> to create a <see cref="PagedList{T}"/> from.</param>
    /// <param name="pageIndex">The page index to store. This constructor does not adjust it.</param>
    /// <param name="pageSize">The number of items per page. <see cref="PageCount"/> is the ceiling of <paramref name="itemCount"/> divided by this value, so it must not be zero.</param>
    /// <param name="itemCount">The total number of items represented by the list. It is stored as given and is not counted from <paramref name="source"/>.</param>
    public PagedList(IEnumerable<T> source, int pageIndex, int pageSize, int itemCount)
    {
        ItemCount = itemCount;
        PageCount = (int)Math.Ceiling((double)itemCount / pageSize);
        PageIndex = pageIndex;
        PageSize = pageSize;

        AddRange(source);
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PagedList{T}"/> that copies only the number of items specified by pageSize
    /// from the given <see cref="IQueryable{T}"/> from a point in the collection determined by pageIndex.
    /// </summary>
    /// <param name="source">The <see cref="IQueryable{T}"/> to create a <see cref="PagedList{T}"/> from.</param>
    /// <param name="pageIndex">The zero-based page to copy. The constructor skips <paramref name="pageIndex"/> multiplied by <paramref name="pageSize"/> items.</param>
    /// <param name="pageSize">The number of items to copy. <see cref="PageCount"/> divides by this value, so it must not be zero.</param>
    public PagedList(IQueryable<T> source, int pageIndex, int pageSize)
    {
        int itemCount = source.Count();
        ItemCount = itemCount;
        PageCount = (int)Math.Ceiling((double)itemCount / pageSize);

        PageIndex = pageIndex;
        PageSize = pageSize;

        AddRange(source.Skip(pageIndex * pageSize).Take(pageSize).ToList());
    }

    #endregion Constructors

    #region IPagedList<T> Members

    /// <summary>
    /// Gets the index of this page. The constructor that copies an <see cref="IQueryable{T}"/> treats it as zero-based. The constructor that copies an entire sequence sets it to 1.
    /// </summary>
    public int PageIndex { get; private set; }

    /// <summary>
    /// Gets the number of items in one page.
    /// </summary>
    public int PageSize { get; private set; }

    /// <summary>
    /// Gets the total number of items represented by the list, including items that are not on this page.
    /// </summary>
    public int ItemCount { get; private set; }

    /// <summary>
    /// Gets the number of pages, calculated as the ceiling of <see cref="ItemCount"/> divided by <see cref="PageSize"/>.
    /// </summary>
    public int PageCount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="PageIndex"/> is greater than 1.
    /// </summary>
    public bool HasPreviousPage => PageIndex > 1;

    /// <summary>
    /// Gets a value indicating whether <see cref="PageIndex"/> is less than <see cref="PageCount"/>.
    /// </summary>
    public bool HasNextPage => PageIndex < PageCount;

    #endregion IPagedList<T> Members
}