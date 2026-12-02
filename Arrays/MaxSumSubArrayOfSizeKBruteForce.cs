public class MaxSumSubArrayOfSizeKBruteForce
{
    public int MaxSumSubArray(int[] nums, int k)
    {
        int maxSum = int.MinValue;

        for (int i = 0; i <= nums.Length - k; i++) {
            
            int sum = 0;
            
            for (int j = i; j < i + k; j++) 
            {  
                sum += nums[j];
            }
               maxSum = Math.Max(sum, maxSum);
            }

        return maxSum;
    }
}