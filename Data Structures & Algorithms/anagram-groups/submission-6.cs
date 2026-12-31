public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var anagramDict = new Dictionary<string, List<string>>();

        foreach(string str in strs){
            var anagramkey = GetAnagramKey(str);
            if(!anagramDict.ContainsKey(anagramkey)){
                anagramDict[anagramkey] = new List<string>();
            }
            anagramDict[anagramkey].Add(str);
        }
        return anagramDict.Values.ToList();
    }

    private string GetAnagramKey(string str){
        int[] charCount = new int[26];
        foreach(char c in str){
            charCount[c - 'a']++;
        }
        return string.Join(",", charCount);
    }
}
