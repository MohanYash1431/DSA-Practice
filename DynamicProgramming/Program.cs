using System;
using DynamicProgramming;

class Program
{
    static void Main()
    {
        SubSetSumRecursion subSetSumRecursion = new SubSetSumRecursion();
        int[] nums = { 3, 34, 4, 12, 5, 2 };
        int sum = 9;
        bool result = subSetSumRecursion.SubSetSum(nums, sum);
        Console.WriteLine($"Is there a subset with sum {sum}? {result}");
    }
}