public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var numAndCountDictionary = new Dictionary<int, int>();

        foreach(int num in nums){
            if(numAndCountDictionary.TryGetValue(num, out var value)){
                numAndCountDictionary[num] = value +1;
            }
            else{
                numAndCountDictionary[num] = 1;
            }
        }

        var countAndNumArr = new List<int>[nums.Length+1];
        foreach(var (key, value) in numAndCountDictionary){
            if(countAndNumArr[value] == null){
                countAndNumArr[value] = new List<int>();
            }
            countAndNumArr[value].Add(key);
        }

        var listOfFreqElems = new List<int>();

        for(int i= countAndNumArr.Length -1; i > 0 && listOfFreqElems.Count < k ; i--){
            if(countAndNumArr[i] != null){
                listOfFreqElems.AddRange(countAndNumArr[i]);
            }
        }

        return listOfFreqElems.Take(k).ToArray();

    }
}
