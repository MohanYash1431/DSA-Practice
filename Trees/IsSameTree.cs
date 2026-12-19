public class IsSameTree
{
    public class TreeNode
    {
        public int Value { get; }
        public TreeNode? Left { get; }
        public TreeNode? Right { get; }

        public TreeNode(int value, TreeNode? left = null, TreeNode? right = null)
        {
            Value = value;
            Left = left;
            Right = right;
        }
    }

    public bool CompareTrees(TreeNode? p, TreeNode? q) {

        if(p == null && q == null) 
        {
            return true;
        }

        if(p == null || q == null)
        {
            return false;
        }

        if(p.Value != q.Value)
        {
            return false;
        }

        return CompareTrees(p.Left, q.Left) && CompareTrees(p.Right, q.Right);
    }
}