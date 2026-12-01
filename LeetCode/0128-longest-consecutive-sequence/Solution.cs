public class Solution {
    public int LongestConsecutive(int[] nums) 
    {
         int maxlength =0;
        var elementset= new HashSet<int>(nums);
        foreach(int item in nums)
        {
            int lengthcount=1;
            if(elementset.Contains(item-1))
            {
                continue;
            }
            int current = item;
             while(elementset.Contains(current+1))
                {
                      current++;

                      lengthcount++;
                }
        

            maxlength=Math.Max(lengthcount,maxlength);


        }

        return maxlength;
        
    }
}