public class Solution {
    public void ReverseString(char[] s) {
        for(int i=0; i<(s.Length/2); i++){
            var temporary = s[i];
            s[i] = s[s.Length-(i+1)];
            s[s.Length-(i+1)] = temporary;
        }
    }
}