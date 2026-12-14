public class BinaryTreeLevelOrderTraversal  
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

 public IList<IList<int>> LevelOrder(TreeNode root) {
        
      List<IList<int>> result = new List<IList<int>>();

        // Base condition
        if (root == null)
            return result;

        Queue<TreeNode> queue = new Queue<TreeNode>();

        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            // Number of nodes at the current level
            int levelSize = queue.Count;

            List<int> level = new List<int>();

            for (int i = 0; i < levelSize; i++)
            {
                TreeNode current = queue.Dequeue();

                level.Add(current.Value);

                // Add left child
                if (current.Left != null)
                    queue.Enqueue(current.Left);

                // Add right child
                if (current.Right != null)
                    queue.Enqueue(current.Right);
            }

            result.Add(level);
        }

        return result;
    }

}