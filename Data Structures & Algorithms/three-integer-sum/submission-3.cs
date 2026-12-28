public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        List<List<int>>sol = new();
        Array.Sort(nums);
        for(int i=0;i<nums.Length;i++){
            if(i>0 && nums[i] == nums[i-1]) continue;
            int left = i+1;
            int right = nums.Length-1;

            while(right>left){
                int sum = nums[i]+nums[left]+nums[right];
                if(sum == 0){
                    sol.Add(new List<int>{nums[i],nums[left],nums[right]});
                    left++;
                    right--;
                    while(right>left && nums[left] == nums[left-1]) left++;
                }

                else if(sum>0) right--;
                else left++;
            }
        }
        return sol;
    }
}
