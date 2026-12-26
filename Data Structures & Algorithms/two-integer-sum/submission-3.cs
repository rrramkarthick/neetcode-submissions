public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var dictForGoneThroughNumbers = new Dictionary<int, int>();
        dictForGoneThroughNumbers[nums[0]]=0;
        for(int i=1; i<nums.Length; i++)
        {
            var keyToSearch = target -nums[i];
            if(dictForGoneThroughNumbers.ContainsKey(keyToSearch)){
                return new[]{dictForGoneThroughNumbers[keyToSearch], i};
            }
            dictForGoneThroughNumbers[nums[i]]=i;
        }
        return new[] {-1,-1};
    }
}
