public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> dict = new();

        foreach(int i in nums){
            dict[i] = dict.ContainsKey(i)? ++dict[i] : 1;
        }

return dict.OrderByDescending(kv => kv.Value).Take(k).Select(kv => kv.Key).ToArray(); 
   }
}
