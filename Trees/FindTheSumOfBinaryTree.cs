public class FindTheSumOfBinaryTree
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }

    public int FindTheSum(TreeNode root)
    {
        if (root == null) return 0;

        return root.val + FindTheSum(root.left) + FindTheSum(root.right);
    }
}