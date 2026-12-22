var grid = new[]
{
    "11000".ToCharArray(),
    "11000".ToCharArray(),
    "00100".ToCharArray(),
    "00011".ToCharArray()
};

// var numberOfIslands = new NumberOfIslandsRecursion();
// Console.WriteLine(numberOfIslands.NumIslands(grid));

var numberOfIslandsBFS = new NumberOfIslandsBFSDirectionArray();
Console.WriteLine(numberOfIslandsBFS.NumIslands(grid));

var numberOfIslandsBFSQueue = new NumberOFIslandsBFSQueue();
Console.WriteLine(numberOfIslandsBFSQueue.NumIslands(grid));
