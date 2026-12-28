public class Solution {
    public int PivotIndex(int[] nums) {
        int leftSum = 0;
        int totalSum = 0;
        for(int i=0; i< nums.Length; i++)
        {
            totalSum +=nums[i];
        }
        int rightSum = totalSum;
        for(int i=0; i< nums.Length; i++){
            if(leftSum == (rightSum-nums[i])){
                return i;
            }
            else
            {
                leftSum +=nums[i];
                rightSum -=nums[i];
            }
        }
        return -1;
    }
}