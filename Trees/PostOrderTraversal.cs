public class PostOrderTraversal
{
    public class TreeNode
    {
        public int Value { get; }
        public TreeNode Left { get; }
        public TreeNode Right { get; }

        public TreeNode(int value, TreeNode left = null, TreeNode right = null)
        {
            Value = value;
            Left = left;
            Right = right;
        }
    }

    public void PostOrder(TreeNode node)
    {
        if (node == null)
        {
            return;
        }

        PostOrder(node.Left);
        PostOrder(node.Right);
        Console.WriteLine(node.Value);
    }
}