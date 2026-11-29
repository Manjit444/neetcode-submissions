public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
      Dictionary<string,List<string>> dict = new();

      foreach(string s in strs){
        var ca = s.ToCharArray();
        Array.Sort(ca);
        string c = new String(ca);

        if(!dict.ContainsKey(c)){
            dict[c] = new();
        }
        
            dict[c].Add(s);
        
      }
      return dict.Values.ToList();
    }
}
