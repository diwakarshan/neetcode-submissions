// using System.Text.RegularExpressions;
public class Solution {
    public bool IsPalindrome(string s) {
        s = Regex.Replace(s,@"[^a-zA-Z0-9]","");
        s = s.ToLower();

        char[] temp = s.ToCharArray();
        Array.Reverse(temp);
        string reversed = new string(temp);

        return s == reversed;

       
    }
}
