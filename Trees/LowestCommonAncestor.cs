public class LowestCommonAncestor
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

    public TreeNode? GetLowestCommonAncestor(TreeNode? root, TreeNode? p, TreeNode? q)
    {
       //If P or q equal to root then return root
        if(p.Value == root.Value || q.Value == root.Value)
        return root;

        //If P is present in left and q is present in right
        else if(p.Value < root.Value && q.Value > root.Value)
        return root;
        
        //If q is present in left and q is present in right
        else if(q.Value < root.Value && p.Value > root.Value)
        return root;

        // If both the p and q are in left
        else if(p.Value < root.Value && q.Value < root.Value)
          return GetLowestCommonAncestor(root.Left!, p, q);
        else
          return GetLowestCommonAncestor(root.Right!, p, q);
    }
}