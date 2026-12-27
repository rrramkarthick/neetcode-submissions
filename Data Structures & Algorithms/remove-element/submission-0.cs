public class Solution {
    public int RemoveElement(int[] nums, int val) {
        for(int i = 0; i < nums.Length-1; i++){
            if(nums[i] == val){

            }
        }
        int index=0;
        int k=0;
        int backPointerIndex=nums.Length-1;
        while(index <= backPointerIndex){
            if(nums[index] == val){
                nums[index] = nums[backPointerIndex];
                nums[backPointerIndex] = val;
                backPointerIndex--;
            }
            else{
                k++;
                index++;
            }
        }
        return k;
    }
}