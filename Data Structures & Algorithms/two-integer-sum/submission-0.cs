public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> map = new();
        for(int i =0;i<nums.Length;i++){
            int rem = target - nums[i];
            if(map.ContainsKey(rem)){
                return new int[2]{map[rem], i};
            }
            map[nums[i]] =i;
        }
        return new int[2]{0,0};
    }
}
