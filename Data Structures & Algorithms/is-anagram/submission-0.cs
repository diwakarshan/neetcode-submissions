public class Solution {
    public bool IsAnagram(string s, string t) {
        char[] first = s.ToCharArray();
        char[] second = t.ToCharArray();
        Array.Sort(first);
        Array.Sort(second);
        return first.SequenceEqual(second);
    }
}
