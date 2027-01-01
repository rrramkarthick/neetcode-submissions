public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int left =0;
        int right= numbers.Length-1;
        while(left < right){
            var sum = numbers[left]+numbers[right];
            if(sum == target)
                break;
            _ = sum > target ? right-- : left++;
        }
        return [left+1, right+1];
    }
}
