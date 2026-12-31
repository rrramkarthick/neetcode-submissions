public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int productTotal=1;
        foreach(int num in nums){
            productTotal = productTotal * num;
        }

        var leftProducts = new int[nums.Length];
        
        var leftProductTotal = 1;
        leftProducts[0] = leftProductTotal;
        for(int i=0; i<nums.Length-1; i++){
            leftProductTotal = nums[i] * leftProductTotal;
            leftProducts[i+1] = leftProductTotal;
        }

        var results = new int[nums.Length];
        var rightProductTotal = 1;
        results[nums.Length-1] = rightProductTotal * leftProducts[nums.Length-1];
        for(int i=nums.Length-1; i > 0; i--){
            rightProductTotal = nums[i] * rightProductTotal;
            results[i-1] = rightProductTotal * leftProducts[i-1];
        }
        results[0] = results[0] * leftProducts[0];
        return results;

    }
}
