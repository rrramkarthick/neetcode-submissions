public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var valueCounts = new Dictionary<int, int>();
        List<int>[] freq = new List<int>[nums.Length + 1];

        foreach(int num in nums)
            valueCounts[num] = valueCounts.GetValueOrDefault(num) + 1;
        
        foreach(var (value, count) in valueCounts){
            if(freq[count] == null)
                freq[count] = new List<int>();
            freq[count].Add(value);
        }

        var results = new List<int>();
        var index = 0;
        for(int i=freq.Length -1; i > 0 && results.Count < k ; i --)
        {
            if(freq[i] != null)
                results.AddRange(freq[i]);
        }

        return results.Take(k).ToArray();

    }
}
