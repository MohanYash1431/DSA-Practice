public class KidsWithGreatestNumberOfCandies {
    public IList<bool> KidsWithCandies(int[] candies, int extraCandies) {
        
       var res = new List<bool>();

        int max = 0;

        if(candies.Length == 0)
        {
            return res;
        }

        for(int i = 0; i < candies.Length; i++)
            max = Math.Max(max, candies[i]);

        for(int i = 0; i < candies.Length; i++)
            res.Add(candies[i] + extraCandies >= max);

        return res;    
    }
}