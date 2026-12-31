public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>();
        foreach(int num in nums){
            set.Add(num);
        }
        var maxCount = 0;
        foreach(int n in set){
            if(set.Contains(n-1))
                continue;
            var startNumber = n;
            var count = 1;
            while(set.Contains(++startNumber)){
                count++;
            }
            if(count > maxCount)
                maxCount = count;
        }

        return maxCount;
    }
}
