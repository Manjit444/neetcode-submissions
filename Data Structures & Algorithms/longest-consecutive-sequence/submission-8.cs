public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length ==0)
            return 0;
        int ans =1;
        int temp =1;
        Array.Sort(nums);
        for(int i =1;i<nums.Length;i++){
            if(nums[i] == nums[i-1]) continue;
            if(nums[i]-nums[i-1] ==1)                temp++;
            else temp =1;
            ans = Math.Max(ans,temp);

        }
        return ans;
    }
}
