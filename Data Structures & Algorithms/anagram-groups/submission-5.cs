public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var anagramsDict = new Dictionary<string, List<string>>();

        foreach(string str in strs){
            var anagramHashString = GetAnagramHashString(str);
            if(!anagramsDict.ContainsKey(anagramHashString))
                anagramsDict[anagramHashString] = new List<string>();
            anagramsDict[anagramHashString].Add(str);
        }
        return anagramsDict.Values.ToList();

    }

    private string GetAnagramHashString(string str){
        int[] charCountArr = new int[26];
        foreach(char c in str){
            charCountArr[c - 'a'] +=1;
        }
        return string.Join("," ,charCountArr);
    }
}
