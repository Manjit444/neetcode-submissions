public class Solution {
    public int Search(int[] nums, int target) {
        int n  = nums.Length;
        for(int i =0;i<nums.Length;i++){
            

            if(i>nums.Length/2) return -1;
            if(nums[i] == target)
                return i;
            else if( nums[n-i-1] == target) 
                return n-i-1;
        }
        return -1;
    }

    
}
