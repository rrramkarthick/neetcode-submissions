public class Solution {
    public int MajorityElement(int[] nums) {
        int value = nums[0];
        int count = 1;
        for(int i=1; i< nums.Length; i++){
            if(value == nums[i])
                count++;
            else{
                count--;
            }
            if(count == 0){
                value = nums[i];
                count = 1;
            }
               
        }
        return value;
    }
}