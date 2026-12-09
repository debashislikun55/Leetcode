public class Solution {
    public int FirstMissingPositive(int[] nums) 
    {
         //calculate the array length

        int n = nums.Length;

        //Place the elements at its home index 

        for(int i=0;i<n;i++)
        {
            while(nums[i]>=1 && nums[i]<=n && nums[i]!=nums[nums[i]-1])
            {
                //swap

                int temp = nums[nums[i]-1]; //3
                nums[nums[i]-1]=nums[i]; //
                nums[i]=temp;
            }
        }

        for(int i=0;i<n;i++)
        {
            if(nums[i]!=i+1)
            {
                return i+1;
            }
        }
        return n+1;

        
    }
}