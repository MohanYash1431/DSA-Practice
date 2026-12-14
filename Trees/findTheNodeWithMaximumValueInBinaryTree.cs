public class FindTheNodeWithMaximumValueInBinaryTree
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

    public int FindMaxValue(TreeNode root)
    {
        if(root == null) return int.MinValue;

        int leftMax = FindMaxValue(root.left);
        int rightMax = FindMaxValue(root.right);
        
        return Math.Max(root.val, Math.Max(leftMax, rightMax));
    }
}