namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods for <see cref="CheckedListBox"/>.
/// </summary>
public static class CheckedListBoxExtensions
{
    extension(CheckedListBox checkedListBox)
    {
        /// <summary>
        /// Checks or unchecks every item in the list.
        /// </summary>
        /// <param name="value"><see langword="true"/> to check every item; <see langword="false"/> to uncheck every item.</param>
        public void SetItemsChecked(bool value)
        {
            for (int i = 0; i < checkedListBox.Items.Count; i++)
            {
                checkedListBox.SetItemChecked(i, value);
            }
        }

        /// <summary>
        /// Assigns the same <see cref="CheckState"/> to every item in the list.
        /// </summary>
        /// <param name="value">The state to assign, including <see cref="CheckState.Indeterminate"/>.</param>
        public void SetItemsCheckState(CheckState value)
        {
            for (int i = 0; i < checkedListBox.Items.Count; i++)
            {
                checkedListBox.SetItemCheckState(i, value);
            }
        }
    }
}
