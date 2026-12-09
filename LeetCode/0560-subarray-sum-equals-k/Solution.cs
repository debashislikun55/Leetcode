public class Solution {
    public int SubarraySum(int[] nums, int k) 
    {
        var seen = new Dictionary<int,int>{[0]=1};

        int total =0;
        int count =0;

        foreach(int item in nums)
        {
            total=total+item;

            if(seen.TryGetValue(total-k,out int times))
            {
                count=count+times;
            }

            seen[total]=seen.GetValueOrDefault(total)+1;

        }

        return count;
        
    }
}