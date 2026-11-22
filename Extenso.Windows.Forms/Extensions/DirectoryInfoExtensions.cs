namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods for <see cref="DirectoryInfo"/>.
/// </summary>
public static class DirectoryInfoExtensions
{
    extension(DirectoryInfo directoryInfo)
    {
        /// <summary>
        /// Creates the directory when it does not already exist.
        /// </summary>
        public void EnsureExists()
        {
            if (!directoryInfo.Exists)
            {
                directoryInfo.Create();
            }
        }
    }
}
