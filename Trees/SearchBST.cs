public class SearchBST
{
    public class TreeNode
    {
        public int Value { get; }
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }

        public TreeNode(int value, TreeNode? left = null, TreeNode? right = null)
        {
            Value = value;
            Left = left;
            Right = right;
        }
    }

    public TreeNode? Search(TreeNode? root, int value)
    {
        if (root == null || root.Value == value)
            return root;
            
        if (value < root.Value)
            return Search(root.Left, value);
        return Search(root.Right, value);
    }
}