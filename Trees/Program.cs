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

        // var levelOrderTraversal = new BinaryTreeLevelOrderTraversal();
        // var levelOrderTree = new BinaryTreeLevelOrderTraversal.TreeNode(1,
        //     new BinaryTreeLevelOrderTraversal.TreeNode(2),
        //     new BinaryTreeLevelOrderTraversal.TreeNode(3)
        // );
        // var levels = levelOrderTraversal.LevelOrder(levelOrderTree);
        // foreach (var level in levels)
        // {
        //     foreach (var value in level)
        //     {
        //         Console.WriteLine(value);
        //     }
        // }

        // var isSameTree = new IsSameTree();
        // var tree1 = new IsSameTree.TreeNode(1,
        //     new IsSameTree.TreeNode(2),
        //     new IsSameTree.TreeNode(3)
        // );
        // var tree2 = new IsSameTree.TreeNode(1,
        //     new IsSameTree.TreeNode(2),
        //     new IsSameTree.TreeNode(3)
        // );
        // Console.WriteLine(isSameTree.CompareTrees(tree1, tree2));  

        // var invertBinaryTree = new InvertBinaryTree();
        // var invertTree = new InvertBinaryTree.TreeNode(1,
        //     new InvertBinaryTree.TreeNode(2),
        //     new InvertBinaryTree.TreeNode(3)
        // );
        // var invertedTree = invertBinaryTree.InvertTree(invertTree);  
        // Console.WriteLine(invertedTree.Value);
        // Console.WriteLine(invertedTree.Left?.Value);
        // Console.WriteLine(invertedTree.Right?.Value);   

        // var invertBinaryTreeQueue = new InvertBinaryTreeQueuebasedapproach();
        // var invertTreeQueue = new InvertBinaryTreeQueuebasedapproach.TreeNode(1,
        //     new InvertBinaryTreeQueuebasedapproach.TreeNode(2),
        //     new InvertBinaryTreeQueuebasedapproach.TreeNode(3)
        // );
        // var invertedTreeQueue = invertBinaryTreeQueue.InvertTree(invertTreeQueue);  
        // Console.WriteLine(invertedTreeQueue.Value);
        // Console.WriteLine(invertedTreeQueue.Left?.Value);
        // Console.WriteLine(invertedTreeQueue.Right?.Value);  

        // var binaryTreePaths = new BinaryTreePaths();
        // var binaryTree = new BinaryTreePaths.TreeNode(1,
        //     new BinaryTreePaths.TreeNode(2),
        //     new BinaryTreePaths.TreeNode(3)
        // );
        // var paths = binaryTreePaths.GetBinaryTreePaths(binaryTree);
        // foreach (var path in paths)
        // {
        //     Console.WriteLine(path);
        // }

        // var zigZagLevelOrder = new ZigZagLevelOrder();
        // var zigZagTree = new ZigZagLevelOrder.TreeNode(1,
        //     new ZigZagLevelOrder.TreeNode(2),
        //     new ZigZagLevelOrder.TreeNode(3)
        // );
        // var zigZagLevels = zigZagLevelOrder.GetZigZagLevelOrder(zigZagTree);
        // foreach (var level in zigZagLevels)
        // {
        //     foreach (var value in level)
        //     {
        //         Console.WriteLine(value);
        //     }
        // }   

        // var searchBST = new SearchBST();
        // var bstTree = new SearchBST.TreeNode(4,
        //     new SearchBST.TreeNode(2,
        //         new SearchBST.TreeNode(1),
        //         new SearchBST.TreeNode(3)
        //     ),
        //     new SearchBST.TreeNode(6,
        //         new SearchBST.TreeNode(5),
        //         new SearchBST.TreeNode(7)
        //     )
        // );
        // var searchResult = searchBST.Search(bstTree, 5);
        // Console.WriteLine(searchResult?.Value); 

        var lowestCommonAncestor = new LowestCommonAncestor();
        var lcaTree = new LowestCommonAncestor.TreeNode(6,
            new LowestCommonAncestor.TreeNode(2,
                new LowestCommonAncestor.TreeNode(0),
                new LowestCommonAncestor.TreeNode(4,
                    new LowestCommonAncestor.TreeNode(3),
                    new LowestCommonAncestor.TreeNode(5)
                )
            ),
            new LowestCommonAncestor.TreeNode(8,
                new LowestCommonAncestor.TreeNode(7),
                new LowestCommonAncestor.TreeNode(9)
            )
        );
        var p = lcaTree.Left; // Node with value 2
        var q = lcaTree.Left.Right; // Node with value 4
        var lcaResult = lowestCommonAncestor.GetLowestCommonAncestor(lcaTree, p, q);
        Console.WriteLine(lcaResult?.Value);

    }
}