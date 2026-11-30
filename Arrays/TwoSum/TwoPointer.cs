public class TwoPointer
{
    public int[] TwoSum(int[] nums, int target)
    {
        int left = 0;

        int right = nums.Length - 1;

        int sum = 0;

        while( left < right)
        {
            sum = nums[left] + nums[right];

            if(sum == target)
            {
                return new int[] {left + 1 , right + 1};
            }
            
            if(sum < target)
            {
                left++;
            }
            else{
                
                right--;
            }

        }

        return new int[] {};
    }
}