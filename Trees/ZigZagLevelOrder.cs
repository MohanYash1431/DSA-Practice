public class ZigZagLevelOrder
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

    public IList<IList<int>> GetZigZagLevelOrder(TreeNode? root) {
        
        var result = new List<IList<int>>();
        if (root == null) return result;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        bool leftToRight = true;

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;
            var level = new List<int>();

            for (int i = 0; i < levelSize; i++)
            {
                var current = queue.Dequeue();
                if (leftToRight)
                    level.Add(current.Value);
                else
                    level.Insert(0, current.Value);

                if (current.Left != null) queue.Enqueue(current.Left);
                if (current.Right != null) queue.Enqueue(current.Right);
            }

            result.Add(level);
            leftToRight = !leftToRight;
        }

        return result;
    }
}