public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string,List<string>> dict = new Dictionary<string,List<string>>();
        foreach(var s in strs){
            char[] charArray = s.ToCharArray();
            Array.Sort(charArray);
            string keyString = new string(charArray);
            if(!dict.ContainsKey(keyString)){
                dict[keyString] = new List<string>();
            }
            dict[keyString].Add(s);
        }
        return dict.Values.ToList<List<string>>();
    }
}
