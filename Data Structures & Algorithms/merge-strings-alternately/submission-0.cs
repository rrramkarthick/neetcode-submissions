public class Solution {
    public string MergeAlternately(string word1, string word2) {
        var sb = new StringBuilder();
        int i=0;
        while(i < Math.Max(word1.Length, word2.Length)){
            if(i < word1.Length){
                sb.Append(word1[i]);
            }
            if(i < word2.Length){
                sb.Append(word2[i]);
            }
            i++;
        }
        return sb.ToString();
    }
}