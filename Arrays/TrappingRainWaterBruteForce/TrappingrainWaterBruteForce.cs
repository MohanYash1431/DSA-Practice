public class TrappingRainWaterBruteForce
{
     public int Trap(int[] height) {

        int n = height.Length;

        if (n == 0)
        {
            return 0;
        }

        int[] prefixMax = new int[n];
        int[] suffixMax = new int[n];

        // Left Maximum
        prefixMax[0] = height[0];

        for (int i = 1; i < n; i++)
        {
            prefixMax[i] = Math.Max(prefixMax[i - 1], height[i]);
        }

        // Right Maximum
        suffixMax[n - 1] = height[n - 1];

        for (int i = n - 2; i >= 0; i--)
        {
            suffixMax[i] = Math.Max(suffixMax[i + 1], height[i]);
        }

        // Calculate trapped water
        int total = 0;

        for (int i = 0; i < n; i++)
        {
            int leftMax = prefixMax[i];
            int rightMax = suffixMax[i];

            if (height[i] < leftMax && height[i] < rightMax)
            {
                total += Math.Min(leftMax, rightMax) - height[i];
            }
        }

        return total;
}
}