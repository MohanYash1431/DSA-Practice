public class SubsetSumTopDownApproach
{
   private bool Solve(int n, int sum, int[] arr, int[,] dp)
    {
        // 1. Base conditions (unchanged)
        if (sum == 0)
            return true;

        if (n == 0)
            return false;

        // 2. Check already calculated result (NEW)
        if (dp[n, sum] != -1)
        {
            return dp[n, sum] == 1;
        }

        // 3. Skip the current element (unchanged)
        bool skip = Solve(n - 1, sum, arr, dp);

        // 4. Take the current element (unchanged)
        bool take = false;

        if (arr[n - 1] <= sum)
        {
            take = Solve(n - 1, sum - arr[n - 1], arr, dp);
        }

        // 5. Store the result (NEW)
        dp[n, sum] = (take || skip) ? 1 : 0;

        return take || skip;
    }

    public bool IsSubsetSum(int[] arr, int sum)
    {
        int n = arr.Length;

        // Create DP matrix
        int[,] dp = new int[n + 1, sum + 1];

        // Initialize all cells with -1
        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= sum; j++)
            {
                dp[i, j] = -1;
            }
        }

        return Solve(n, sum, arr, dp);
    }
}   