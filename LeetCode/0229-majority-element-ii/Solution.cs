public class Solution {
    public IList<int> MajorityElement(int[] nums) 
    {
        int element1=0,element2=0;
        int count1=0,count2=0;

        foreach(int x in nums)
        {
            if(count1==0 && x!=element2)
            {
                count1=1;
                element1=x;
            }

            else if(count2==0 && x!=element1)
            {
                count2=1;
                element2=x;
            }

            else if(element1==x)
            {
                count1++;
            }

            else if (element2==x)
            {
                count2++;
            }

            else
            {
                count1--;
                count2--;
            }

            
        }
       
        int c1=0;
        int c2=0;
        foreach(int x in nums)
        {
            if(x==element1)
            {
                c1++;
            }

            else if (x==element2)
            {
                c2++;
            }
        }

        var result = new List<int>();
        int threshold=(nums.Length)/3;
        if(c1>threshold)
        {
            result.Add(element1);
        }

        if(c2>threshold)
        {
            result.Add(element2);
        }

        return result;
    }
}