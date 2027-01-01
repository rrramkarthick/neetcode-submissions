public class Solution {
    public void MoveZeroes(int[] nums) {
        int i=0;
        int j= 1;
        while(j<nums.Length){
            if(nums[i]==0){
                while(j < nums.Length-1 && nums[j]==0){
                    j++;
                }
                nums[i] = nums[j];
                nums[j] = 0;
            }
            i++;
            j++;
            
        }
    }
}