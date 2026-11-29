BubbleSort bubbleSort = new BubbleSort();
int[] nums = { 5, 3, 8, 4, 2 };
bubbleSort.Sort(nums);

for (int i = 0; i < nums.Length; i++)
{
    Console.WriteLine(nums[i]);
}