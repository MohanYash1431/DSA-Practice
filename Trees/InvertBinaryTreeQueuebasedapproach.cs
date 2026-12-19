public class InvertBinaryTreeQueuebasedapproach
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
        if (root == null)
            return null;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            var temp = current.Left;
            current.Left = current.Right;
            current.Right = temp;

            if (current.Left != null)
                queue.Enqueue(current.Left);
                
            if (current.Right != null)
                queue.Enqueue(current.Right);
        }

        return root;
    }
}