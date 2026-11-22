namespace Extenso.Windows.Forms.Wizard;

/// <summary>
/// Stores wizard pages in key order and tracks which page is current.
/// </summary>
/// <remarks>
/// The <see cref="int"/> key determines page order. A smaller key comes before a larger key, and the keys do not have to be contiguous.
/// <see cref="MovePageNext"/> and <see cref="MovePagePrevious"/> move to the nearest key in that direction.
/// </remarks>
public class WizardPageCollection : Dictionary<int, IWizardPage>
{
    #region Properties

    /// <summary>
    /// Gets a value indicating whether <see cref="MovePageNext"/> can leave the current page.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when the collection contains more than one page and <see cref="PageLocation"/> is not <see cref="WizardPageLocation.End"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public bool CanMoveNext => Count != 1 && Count > 0 && PageLocation != WizardPageLocation.End;

    /// <summary>
    /// Gets a value indicating whether <see cref="MovePagePrevious"/> can leave the current page.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when the collection contains more than one page and <see cref="PageLocation"/> is not <see cref="WizardPageLocation.Start"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public bool CanMovePrevious => Count != 1 && Count > 0 && PageLocation != WizardPageLocation.Start;

    /// <summary>
    /// Gets the page that is current, or <see langword="null"/> before the first move and after <see cref="Reset"/>.
    /// </summary>
    public IWizardPage CurrentPage { get; private set; }

    /// <summary>
    /// Gets the page with the smallest key.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the collection contains no pages.</exception>
    public IWizardPage FirstPage => this[this.Min(x => x.Key)];

    /// <summary>
    /// Gets the page with the largest key.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the collection contains no pages.</exception>
    public IWizardPage LastPage => this[this.Max(x => x.Key)];

    /// <summary>
    /// Gets the location of <see cref="CurrentPage"/> within the collection.
    /// </summary>
    public WizardPageLocation PageLocation { get; private set; }

    #endregion Properties

    #region Constructor

    /// <summary>
    /// Initializes a new, empty collection whose <see cref="PageLocation"/> is <see cref="WizardPageLocation.Start"/>.
    /// </summary>
    public WizardPageCollection()
    {
        PageLocation = WizardPageLocation.Start;
    }

    #endregion Constructor

    #region Delegates & Events

    /// <summary>
    /// Represents the method that handles <see cref="WizardPageLocationChanged"/>.
    /// </summary>
    /// <param name="e">The previous and current page keys.</param>
    public delegate void WizardPageLocationChangedEventHanlder(WizardPageLocationChangedEventArgs e);

    /// <summary>
    /// Occurs after a move method changes <see cref="CurrentPage"/>.
    /// </summary>
    public event WizardPageLocationChangedEventHanlder WizardPageLocationChanged;

    #endregion Delegates & Events

    #region Public Methods

    /// <summary>
    /// Finds the key under which a page is stored.
    /// </summary>
    /// <param name="wizardPage">The page to find. Comparison uses <see cref="object.Equals(object)"/>.</param>
    /// <returns>The page's key, or -1 when the page is not in the collection.</returns>
    public int IndexOf(IWizardPage wizardPage)
    {
        foreach (var kv in this)
        {
            if (kv.Value.Equals(wizardPage))
            {
                return kv.Key;
            }
        }
        return -1;
    }

    /// <summary>
    /// Makes the page with the smallest key current and raises <see cref="WizardPageLocationChanged"/>.
    /// </summary>
    /// <returns>The page that became current.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the collection contains no pages.</exception>
    public IWizardPage MovePageFirst()
    {
        int previousPageIndex = IndexOf(CurrentPage);

        PageLocation = WizardPageLocation.Start;
        // Find the index of the first page
        int firstPageIndex = this.Min(x => x.Key);

        // Set the current page to be the first page
        CurrentPage = this[firstPageIndex];

        NotifyPageChanged(previousPageIndex);

        return CurrentPage;
    }

    /// <summary>
    /// Makes the page with the largest key current and raises <see cref="WizardPageLocationChanged"/>.
    /// </summary>
    /// <returns>The page that became current.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the collection contains no pages.</exception>
    public IWizardPage MovePageLast()
    {
        int previousPageIndex = IndexOf(CurrentPage);

        PageLocation = WizardPageLocation.End;
        // Find the index of the last page
        int lastPageIndex = this.Max(x => x.Key);

        // Set the current page to be the last page
        CurrentPage = this[lastPageIndex];

        NotifyPageChanged(previousPageIndex);

        return CurrentPage;
    }

    /// <summary>
    /// Makes the page with the next greater key current and raises <see cref="WizardPageLocationChanged"/>.
    /// </summary>
    /// <returns>
    /// The page that became current, or <see langword="null"/> when <see cref="CurrentPage"/> is <see langword="null"/> or <see cref="PageLocation"/> is already <see cref="WizardPageLocation.End"/>.
    /// </returns>
    /// <remarks>
    /// The new <see cref="PageLocation"/> is <see cref="WizardPageLocation.End"/> when the chosen page has the largest key; otherwise it is <see cref="WizardPageLocation.Middle"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when the current page is not the last page but no stored page has a greater key.</exception>
    public IWizardPage MovePageNext()
    {
        int previousPageIndex = IndexOf(CurrentPage);

        if (PageLocation != WizardPageLocation.End &&
            CurrentPage != null)
        {
            // Find the index of the next page
            int nextPageIndex = this.Where(x => x.Key > IndexOf(CurrentPage)).Min(x => x.Key);

            // Find the index of the last page
            int lastPageIndex = this.Max(x => x.Key);

            // If the next page is the last page
            PageLocation = nextPageIndex == lastPageIndex ? WizardPageLocation.End : WizardPageLocation.Middle;

            // Set the current page to be the next page
            CurrentPage = this[nextPageIndex];
            NotifyPageChanged(previousPageIndex);

            return CurrentPage;
        }
        return null;
    }

    /// <summary>
    /// Makes the page with the next smaller key current and raises <see cref="WizardPageLocationChanged"/>.
    /// </summary>
    /// <returns>
    /// The page that became current, or <see langword="null"/> when <see cref="CurrentPage"/> is <see langword="null"/> or <see cref="PageLocation"/> is already <see cref="WizardPageLocation.Start"/>.
    /// </returns>
    /// <remarks>
    /// The new <see cref="PageLocation"/> is <see cref="WizardPageLocation.Start"/> when the chosen page has the smallest key; otherwise it is <see cref="WizardPageLocation.Middle"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when the current page is not the first page but no stored page has a smaller key.</exception>
    public IWizardPage MovePagePrevious()
    {
        int prevPageIndex = IndexOf(CurrentPage);

        if (PageLocation != WizardPageLocation.Start && CurrentPage != null)
        {
            // Find the index of the previous page
            int previousPageIndex = this.Where(x => x.Key < IndexOf(CurrentPage)).Max(x => x.Key);

            // Find the index of the first page
            int firstPageIndex = this.Min(x => x.Key);

            // If the previous page is the first page
            PageLocation = previousPageIndex == firstPageIndex ? WizardPageLocation.Start : WizardPageLocation.Middle;

            CurrentPage = this[previousPageIndex];

            NotifyPageChanged(prevPageIndex);

            return CurrentPage;
        }
        return null;
    }

    /// <summary>
    /// Clears <see cref="CurrentPage"/> and sets <see cref="PageLocation"/> to <see cref="WizardPageLocation.Start"/>.
    /// </summary>
    /// <remarks>The pages remain in the collection.</remarks>
    public void Reset()
    {
        CurrentPage = null;
        PageLocation = WizardPageLocation.Start;
    }

    #endregion Public Methods

    #region private Methods

    private void NotifyPageChanged(int previousPageIndex)
    {
        if (WizardPageLocationChanged != null)
        {
            var e = new WizardPageLocationChangedEventArgs
            {
                PageLocation = PageLocation,
                PageIndex = IndexOf(CurrentPage),
                PreviousPageIndex = previousPageIndex
            };
            WizardPageLocationChanged(e);
        }
    }

    #endregion private Methods
}
