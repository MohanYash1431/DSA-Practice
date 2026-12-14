using System;
class Program
{
    static void Main()
    {
        // var tree = new FindTheSumOfBinaryTree.TreeNode(1,
        //     new FindTheSumOfBinaryTree.TreeNode(2),
        //     new FindTheSumOfBinaryTree.TreeNode(3)
        // );

        // var finder = new FindTheSumOfBinaryTree();
        // Console.WriteLine(finder.FindTheSum(tree));

        // var depthFinder = new FindMaxDepthOrHeightOfBinaryTree();
        // var depthTree = new FindMaxDepthOrHeightOfBinaryTree.TreeNode(1,
        //     new FindMaxDepthOrHeightOfBinaryTree.TreeNode(2),
        //     new FindMaxDepthOrHeightOfBinaryTree.TreeNode(3)
        // );
        // Console.WriteLine(depthFinder.FindMaxDepth(depthTree));

        // var maxFinder = new FindTheNodeWithMaximumValueInBinaryTree();
        // var maxTree = new FindTheNodeWithMaximumValueInBinaryTree.TreeNode(1,
        //     new FindTheNodeWithMaximumValueInBinaryTree.TreeNode(2),
        //     new FindTheNodeWithMaximumValueInBinaryTree.TreeNode(3)
        // );
        // Console.WriteLine(maxFinder.FindMaxValue(maxTree));

        // var preOrderTraversal = new PreOrderTraversal();
        // var preOrderTree = new PreOrderTraversal.TreeNode(1,
        //     new PreOrderTraversal.TreeNode(2),
        //     new PreOrderTraversal.TreeNode(3)
        // );
        // preOrderTraversal.PreOrder(preOrderTree);   

        // var inOrderTraversal = new Solution();
        // var inOrderTree = new TreeNode(1,
        //     new TreeNode(2),
        //     new TreeNode(3)
        // );
        // foreach (var value in inOrderTraversal.InorderTraversal(inOrderTree))
        // {
        //     Console.WriteLine(value);
        // }

        // var postOrderTraversal = new PostOrderTraversal();
        // var postOrderTree = new PostOrderTraversal.TreeNode(1,
        //     new PostOrderTraversal.TreeNode(2),
        //     new PostOrderTraversal.TreeNode(3)
        // );
        // postOrderTraversal.PostOrder(postOrderTree);    

        var levelOrderTraversal = new BinaryTreeLevelOrderTraversal();
        var levelOrderTree = new BinaryTreeLevelOrderTraversal.TreeNode(1,
            new BinaryTreeLevelOrderTraversal.TreeNode(2),
            new BinaryTreeLevelOrderTraversal.TreeNode(3)
        );
        var levels = levelOrderTraversal.LevelOrder(levelOrderTree);
        foreach (var level in levels)
        {
            foreach (var value in level)
            {
                Console.WriteLine(value);
            }
        }
    }
}