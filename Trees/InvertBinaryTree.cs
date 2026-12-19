public class InvertBinaryTree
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
    
     public TreeNode InvertTree(TreeNode root) {

        // Base condition
        if (root == null)
            return null;

        // Swap left and right children
        TreeNode temp = root.Left;
        root.Left = root.Right;
        root.Right = temp;

        // Recursively invert left and right subtrees
        InvertTree(root.Left);
        InvertTree(root.Right);

        return root;
        
    }   
}