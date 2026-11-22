namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods for <see cref="TreeView"/> and <see cref="TreeNode"/>.
/// </summary>
public static class TreeViewExtensions
{
    extension(TreeView treeView)
    {
        /// <summary>
        /// Finds a root node whose <see cref="TreeNode.FullPath"/> equals the specified path.
        /// </summary>
        /// <param name="path">The full path to compare. The comparison is case-sensitive.</param>
        /// <returns>The matching root node, or <see langword="null"/> when no root node matches.</returns>
        /// <exception cref="InvalidOperationException">Thrown when more than one root node has the same full path.</exception>
        /// <remarks>Child nodes are not searched.</remarks>
        public TreeNode GetNodeByFullPath(string path) =>
            treeView.Nodes.OfType<TreeNode>().Where(x => x.FullPath == path).SingleOrDefault();

        /// <summary>
        /// Finds a root node whose <see cref="TreeNode.Name"/> equals the specified name.
        /// </summary>
        /// <param name="nodeName">The name to compare. The comparison is case-sensitive.</param>
        /// <returns>The matching root node, or <see langword="null"/> when no root node matches.</returns>
        /// <exception cref="InvalidOperationException">Thrown when more than one root node has the same name.</exception>
        /// <remarks>Child nodes are not searched.</remarks>
        public TreeNode GetNodeByName(string nodeName) =>
            treeView.Nodes.OfType<TreeNode>().Where(x => x.Name == nodeName).SingleOrDefault();

        /// <summary>
        /// Finds a root node whose <see cref="TreeNode.Text"/> equals the specified text.
        /// </summary>
        /// <param name="nodeText">The text to compare. The comparison is case-sensitive.</param>
        /// <returns>The matching root node, or <see langword="null"/> when no root node matches.</returns>
        /// <exception cref="InvalidOperationException">Thrown when more than one root node has the same text.</exception>
        /// <remarks>Child nodes are not searched.</remarks>
        public TreeNode GetNodeByText(string nodeText) =>
            treeView.Nodes.OfType<TreeNode>().Where(x => x.Text == nodeText).SingleOrDefault();
    }

    extension(TreeNode treeNode)
    {
        /// <summary>
        /// Finds an immediate child whose <see cref="TreeNode.Text"/> equals the specified text.
        /// </summary>
        /// <param name="nodeText">The text to compare. The comparison is case-sensitive.</param>
        /// <returns>The matching child, or <see langword="null"/> when no immediate child matches.</returns>
        /// <exception cref="InvalidOperationException">Thrown when more than one immediate child has the same text.</exception>
        /// <remarks>Grandchildren and deeper descendants are not searched.</remarks>
        public TreeNode GetNodeByText(string nodeText) =>
            treeNode.Nodes.OfType<TreeNode>().Where(x => x.Text == nodeText).SingleOrDefault();
    }
}
