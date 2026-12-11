public class Solution {
    public IList<IList<int>> ThreeSum(int[] nums) 
    {
        int n = nums.Length;
        var result = new List<IList<int>>();
        var seen = new HashSet<string>();



        for(int i =0;i<n;i++)
        {
            var thirdhash = new HashSet<int>(); 


            for(int j=i+1;j<n;j++)
            {
                
                    int third = -(nums[i]+nums[j]);
                    if(thirdhash.Contains(third))
                    {
                        int[] triplet = new int[]{nums[i],nums[j],third};
                        Array.Sort(triplet);
                        string key = $"{triplet[0]},{triplet[1]},{triplet[2]}";
                        if(seen.Add(key))
                        {
                            result.Add(triplet);
                        }

                    }
                    thirdhash.Add(nums[j]);
                
            }
        }
        return result;
        
    }
}