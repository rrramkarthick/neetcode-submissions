public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var anagramHashDictonary = new Dictionary<string, List<string>>();

        for(int i=0; i< strs.Length; i++){
            var key = GetAnagramHashString(strs[i]);
            if(anagramHashDictonary.ContainsKey(key)){
                anagramHashDictonary[key].Add(strs[i]);
            }
            else{
                anagramHashDictonary[key] = new List<string>() { strs[i] };
            }
        }
        return anagramHashDictonary.Values.ToList();
    }

    private string GetAnagramHashString(string word)
    {
        int[] charCountArr = new int[26];
        foreach(char c in word){
            charCountArr[c - 'a']++;
        }
        return string.Join(",", charCountArr);
    }
}
