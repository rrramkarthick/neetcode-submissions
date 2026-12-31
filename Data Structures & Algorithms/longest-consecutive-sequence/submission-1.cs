public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>(nums);
        var maxCount = 0;
        foreach(int n in set){
            if(set.Contains(n-1))
                continue;
            var startNumber = n;
            var count = 1;
            while(set.Contains(++startNumber)){
                count++;
            }
            maxCount = Math.Max(maxCount, count);
        }

        return maxCount;
    }
}
