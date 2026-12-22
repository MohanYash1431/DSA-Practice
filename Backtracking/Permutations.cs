public class Permutations
{public IList<IList<int>> Permute(int[] nums) {

        //store final results
        var res = new List<IList<int>>();

        //Store Current permutation
        var ds = new List<int>();

        //Store used flag
        bool[] mp = new bool[nums.Length];

        //Call function(nums, res, ds, mp)
        Solve(nums, res, ds, mp);
        return res;
        
    }

    private void Solve(int[] nums, IList<IList<int>> res, List<int> ds, bool[] mp)
    {
        //Base Condition
        if(ds.Count == nums.Length)
        {
            res.Add(new List<int>(ds));
            return;
        }

        //for each nums element, if element not true in mp , choose, Explore, Undo/BackTrack
        for(int i = 0; i < nums.Length; i++)
        {
            if(!mp[i])
            {
                //Choose
                ds.Add(nums[i]);
                mp[i] = true;

                //Explore
                Solve(nums, res, ds, mp);

                //Undo/BackTrack
                mp[i] = false;
                ds.RemoveAt(ds.Count -1);
            }
        }
    }
}