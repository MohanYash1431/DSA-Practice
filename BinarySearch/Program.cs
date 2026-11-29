BasicBinarySearch bbs = new BasicBinarySearch();
int[] searchTest = { 1, 2, 3, 4, 5 };
int target = 3;
int searchResult = bbs.BinarySearch(searchTest, target);
Console.WriteLine(searchResult);

// Test case where the target is not in the array
target = 6;
searchResult = bbs.BinarySearch(searchTest, target);
Console.WriteLine(searchResult);