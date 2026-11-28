public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
            return false;
        
        Dictionary<char, int> str1 = new();
        Dictionary<char, int> str2 = new();

        for(int i =0;i<s.Length;i++){
            char c1 = s[i];
            char c2 = t[i];
            if(str1.ContainsKey(c1))
                str1[c1]++;
            else
                str1[c1] =1;

            if(str2.ContainsKey(c2))
                str2[c2]++;
            else
                str2[c2] = 1;
        }

        foreach(var kv in str1){
            if(!str2.ContainsKey(kv.Key))
                return false;
            else if (str2[kv.Key] != kv.Value)
            return false;
        }
        return true;
    }
}
