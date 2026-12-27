public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        var longCommonPrefix = string.Empty;
        for(int c=0; c < strs[0].Length; c++){
            for(int i=1; i<strs.Length; i++){
                if(c >= strs[i].Length || strs[0][c] != strs[i][c]){
                    return longCommonPrefix;
                }
            }
           longCommonPrefix += strs[0][c]; 
        }
        return longCommonPrefix;
    }
}