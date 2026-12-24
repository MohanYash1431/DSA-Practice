public class GetConcatenation {
    public int[] GetConcatenationMethod(int[] nums) {

          //Find array length
        int n = nums.Length;

        //Create Ans array
        int[] ans = new int[ n * 2];

        //Iterate through each element and add them one by one in ans array
        for(int i = 0; i < n; i++)
        {
            //Add each elemnt
            ans[i] = nums[i];
            ans[i + n] = nums[i];
        }

       return ans;
    }
}