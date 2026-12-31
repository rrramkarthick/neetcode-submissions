public class Solution {
    public bool IsPalindrome(string s) {
        int fStart=0;
        int bStart= s.Length -1;
        while(fStart < bStart){
            if(!char.IsLetterOrDigit(s[fStart])){
                fStart++;
                continue;
            }
            if(!char.IsLetterOrDigit(s[bStart])){
                bStart--;
                continue;
            }
                
            if(char.ToLower(s[fStart]) != char.ToLower(s[bStart]))
                return false;
            bStart--;
            fStart++;
        }
        return true;
    }
}
