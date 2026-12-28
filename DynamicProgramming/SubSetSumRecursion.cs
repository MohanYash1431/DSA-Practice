public class SubSetSumRecursion
{
    public bool SubSetSum(int[] nums, int sum)
    {
        return SubSetSumHelper(nums, sum, nums.Length);
    }

    private bool SubSetSumHelper(int[] nums, int sum, int n)
    {
        if (sum == 0)
            return true;
        if (n == 0)
            return false;

        if (nums[n - 1] > sum)
            return SubSetSumHelper(nums, sum, n - 1);

        return SubSetSumHelper(nums, sum, n - 1) || SubSetSumHelper(nums, sum - nums[n - 1], n - 1);
    }
}