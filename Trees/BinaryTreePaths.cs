public class BinaryTreePaths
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

    public IList<string> GetBinaryTreePaths(TreeNode? root) {

        List<string> result = new List<string>();

        Solve(root, "", result);

        return result;
        
    }

    public void Solve(TreeNode? root, string path, List<string> result)
    {
        if(root == null)
        {
            return;
        }

        //Add Current node value
        path += root.Value.ToString();

        //Check leaf node
        if(root.Left == null && root.Right == null)
        {
            result.Add(path);
            return;
        }

        //Recursive calls
        Solve(root.Left, path + "->", result);
        Solve(root.Right, path + "->", result);
    }
}
