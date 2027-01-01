public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int left =0;
        int right= numbers.Length-1;
        while(numbers[left]+numbers[right]!=target){
            _ = (numbers[left]+numbers[right]) > target ? right-- : left++;
        }
        return [left+1, right+1];
    }
}
