public class ShopInCandyStore
{
    public List<int> MaxCandies(int[] prices, int k)
    {
       Array.Sort(prices);

               int minCost = 0;
               int maxCost = 0;

               // Step 1: Calculate minimum cost
               int buy = 0;
               int freeIdx = prices.Length - 1;

               while (buy <= freeIdx)
               {
                   minCost += prices[buy];

                   buy++;

                   freeIdx -= k;
               }

               // Step 2: Calculate maximum cost
               buy = prices.Length - 1;
               freeIdx = 0;

               while (freeIdx <= buy)
               {
                   maxCost += prices[buy];

                   buy--;

                   freeIdx += k;
               }

               return new List<int> { minCost, maxCost };
}
}