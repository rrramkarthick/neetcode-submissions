public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var seenNums = new Dictionary<int, int>();
        for(int i=0; i< nums.Length; i++){
            if(seenNums.TryGetValue(target - nums[i] , out var value)){
                return [value, i];
            }
            seenNums[nums[i]] = i;
        }
        return [-1, -1];
    }
}
