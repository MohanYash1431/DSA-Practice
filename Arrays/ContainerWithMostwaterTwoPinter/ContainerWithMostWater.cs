public class ContainerWithMostWater
{
    public int MaxArea(int[] height) {
        
        //Left pointer
        //Right Pointer
        // Area
        //Check if left pointer is smaller that right pointer
        //Calculate Area
        //Get Max area
        //if height of left > height of right 
        // increase left
        //increase right

        int left = 0;

        int right = height.Length - 1;

        int maxArea = 0;

        while (left < right)
        {
            int area = Math.Min(height[left], height[right]) * (right - left);

            maxArea = Math.Max(maxArea, area);

            if(height[left] < height[right])
            {
                left++;
            }
            else{
                right--;
            }
        }
        return maxArea;
    }
}
