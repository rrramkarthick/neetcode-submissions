public class Solution {
    public int PivotIndex(int[] nums) {
        int leftSum= 0;
        int totalSum= 0;
        foreach(int num in nums){
            totalSum +=num;
        }
        int rightSum= totalSum;
        for(int i =0; i < nums.Length;i++){
            if(leftSum == (rightSum-nums[i]))
                return i;
            
            leftSum+=nums[i];
            rightSum-=nums[i];
        }
        return -1;
    }
}