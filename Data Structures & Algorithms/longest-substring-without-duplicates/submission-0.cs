public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> set = new();
        int left =0, max =0; 
        for(int right=0;right<s.Length;right++){
            while(set.Contains(s[right])){
                set.Remove(s[left]);
                left++;
                }
            set.Add(s[right]);
            max = Math.Max(max,set.Count);
            
        }
        return max;
    }
}
