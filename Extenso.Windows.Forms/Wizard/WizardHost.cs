using System.ComponentModel;

namespace Extenso.Windows.Forms.Wizard;

/// <summary>
/// Hosts a <see cref="WizardPageCollection"/> and provides first, previous, next, and last navigation.
/// </summary>
/// <remarks>
/// <para>
/// Moving forward and finishing require <see cref="IWizardPage.PageValid"/> to be <see langword="true"/>.
/// Moving backward does not check that property. Every successful move still saves the page being left.
/// </para>
/// <para>
/// On the last page, the last button is labeled "Finish" when it is visible. Otherwise the next button is labeled "Finish".
/// Finishing saves the last page, resets <see cref="WizardPages"/>, and sets <see cref="Form.DialogResult"/> to <see cref="DialogResult.OK"/> only when <see cref="WizardCompleted"/> has a subscriber.
/// </para>
/// </remarks>
public partial class WizardHost : Form
{
    private const string VALIDATION_MESSAGE = "Current page is not valid. Please fill in required information";

    #region Properties

    private bool navigationEnabled = true;

    /// <summary>
    /// Gets or sets a value indicating whether the first, previous, next, and last buttons are enabled.
    /// </summary>
    /// <remarks>
    /// The setter writes the enabled state of those four buttons directly.
    /// A later call to <see cref="UpdateNavigation"/> replaces that state from the current page and does not read this property.
    /// </remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool NavigationEnabled
    {
        get => navigationEnabled;
        set
        {
            btnFirst.Enabled = value;
            btnPrevious.Enabled = value;
            btnNext.Enabled = value;
            btnLast.Enabled = value;
            navigationEnabled = value;
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the first button is visible.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowFirstButton
    {
        get => btnFirst.Visible;
        set => btnFirst.Visible = value;
    }

    /// <summary>
    /// Gets or sets a value indicating whether the last button is visible.
    /// </summary>
    /// <remarks>
    /// When this is <see langword="true"/> on the last page, <see cref="UpdateNavigation"/> labels the last button "Finish" and hides the next button.
    /// When this is <see langword="false"/>, the next button is labeled "Finish" instead.
    /// </remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowLastButton
    {
        get => btnLast.Visible;
        set => btnLast.Visible = value;
    }

    /// <summary>
    /// Gets or sets the pages displayed by the host.
    /// </summary>
    /// <remarks>
    /// The constructor assigns an empty collection and handles its <see cref="WizardPageCollection.WizardPageLocationChanged"/> event by calling <see cref="LoadNextPage"/>.
    /// A collection assigned to this property later is not attached to that handler.
    /// </remarks>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public WizardPageCollection WizardPages { get; set; }

    #endregion Properties

    #region Delegates & Events

    /// <summary>
    /// Represents the method that handles <see cref="WizardCompleted"/>.
    /// </summary>
    public delegate void WizardCompletedEventHandler();

    /// <summary>
    /// Occurs when the user finishes the wizard from a valid page.
    /// </summary>
    /// <remarks>
    /// The host saves the last page, calls <see cref="WizardPageCollection.Reset"/>, and sets <see cref="Form.DialogResult"/> to <see cref="DialogResult.OK"/> only when this event has at least one subscriber.
    /// </remarks>
    public event WizardCompletedEventHandler WizardCompleted;

    #endregion Delegates & Events

    #region Constructor & Window Event Handlers

    /// <summary>
    /// Initializes a new instance of the <see cref="WizardHost"/> class with an empty <see cref="WizardPages"/> collection.
    /// </summary>
    public WizardHost()
    {
        InitializeComponent();
        WizardPages = [];
        WizardPages.WizardPageLocationChanged += new WizardPageCollection.WizardPageLocationChangedEventHanlder(WizardPages_WizardPageLocationChanged);
    }

    private void WizardPages_WizardPageLocationChanged(WizardPageLocationChangedEventArgs e) => LoadNextPage(e.PageIndex, e.PreviousPageIndex, true);

    #endregion Constructor & Window Event Handlers

    #region Private Methods

    /// <summary>
    /// Sets the navigation buttons' captions, visibility, and enabled state from the current page position.
    /// </summary>
    /// <remarks>This method does not read <see cref="NavigationEnabled"/>.</remarks>
    public void UpdateNavigation()
    {
        #region Reset

        btnNext.Enabled = true;
        btnNext.Visible = true;

        btnLast.Text = "Last >>";
        btnLast.Enabled = ShowLastButton;

        #endregion Reset

        bool canMoveNext = WizardPages.CanMoveNext;
        bool canMovePrevious = WizardPages.CanMovePrevious;

        btnPrevious.Enabled = canMovePrevious;
        btnFirst.Enabled = canMovePrevious;

        if (canMoveNext)
        {
            btnNext.Text = "Next >";
            btnNext.Enabled = true;

            if (ShowLastButton)
            {
                btnLast.Enabled = true;
            }
        }
        else
        {
            if (ShowLastButton)
            {
                btnLast.Text = "Finish";
                btnNext.Visible = false;
            }
            else
            {
                btnNext.Text = "Finish";
                btnNext.Visible = true;
            }
        }
    }

    private bool CheckPageIsValid()
    {
        if (!WizardPages.CurrentPage.PageValid)
        {
            MessageBox.Show(
                string.Concat(VALIDATION_MESSAGE, Environment.NewLine, Environment.NewLine, WizardPages.CurrentPage.ValidationMessage),
                "Details Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);
            return false;
        }
        return true;
    }

    private void NotifyWizardCompleted()
    {
        if (WizardCompleted != null)
        {
            OnWizardCompleted();
            WizardCompleted();
        }
    }

    private void OnWizardCompleted()
    {
        WizardPages.LastPage.Save();
        WizardPages.Reset();
        this.DialogResult = DialogResult.OK;
    }

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Displays the page with the specified key, optionally saving the page being left.
    /// </summary>
    /// <param name="pageIndex">The key of the page to display. The method does nothing when this is -1.</param>
    /// <param name="previousPageIndex">The key of the page to save first. No page is saved when this is -1.</param>
    /// <param name="savePreviousPage"><see langword="true"/> to call <see cref="IWizardPage.Save"/> on the previous page; otherwise, <see langword="false"/>.</param>
    /// <remarks>
    /// The previous page is saved before the new page's <see cref="IWizardPage.Content"/> is shown and <see cref="IWizardPage.Load"/> is called.
    /// The method then calls <see cref="UpdateNavigation"/>.
    /// </remarks>
    public void LoadNextPage(int pageIndex, int previousPageIndex, bool savePreviousPage)
    {
        if (pageIndex != -1)
        {
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(WizardPages[pageIndex].Content);
            if (savePreviousPage && previousPageIndex != -1)
            {
                WizardPages[previousPageIndex].Save();
            }
            WizardPages[pageIndex].Load();
            UpdateNavigation();
        }
    }

    /// <summary>
    /// Shows the first page.
    /// </summary>
    /// <remarks><see cref="WizardPageCollection.MovePageFirst"/> raises the location-changed event, which calls <see cref="LoadNextPage"/>.</remarks>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="WizardPages"/> contains no pages.</exception>
    public void LoadWizard() => WizardPages.MovePageFirst();

    #endregion Public Methods

    #region Event Handlers

    private void btnFirst_Click(object sender, EventArgs e) =>
        //if (!CheckPageIsValid()) //Maybe doesn't matter if move back; only matters if move forward
        //{ return; }

        WizardPages.MovePageFirst();

    private void btnLast_Click(object sender, EventArgs e)
    {
        if (!CheckPageIsValid())
        { return; }

        if (WizardPages.CanMoveNext)
        {
            WizardPages.MovePageLast();
        }
        else
        {
            //This is the finish button and it has been clicked
            NotifyWizardCompleted();
        }
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        if (!CheckPageIsValid())
        { return; }

        if (WizardPages.CanMoveNext)
        {
            WizardPages.MovePageNext();
        }
        else
        {
            //This is the finish button and it has been clicked
            NotifyWizardCompleted();
        }
    }

    private void btnPrevious_Click(object sender, EventArgs e) =>
        //if (!CheckPageIsValid()) //Maybe doesn't matter if move back; only matters if move forward
        //{ return; }

        WizardPages.MovePagePrevious();

    #endregion Event Handlers
}
