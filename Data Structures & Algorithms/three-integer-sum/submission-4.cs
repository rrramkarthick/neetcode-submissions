public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        var result = new List<List<int>>();
        for(int i=0; i < nums.Length-2 && nums[i]<=0; i++){
            
            if(i > 0 && nums[i] == nums[i-1])
                continue;

            var sum = nums[i];
            int left= i+1;
            int right = nums.Length-1;

            while(left < right){
                var total = sum + nums[left] + nums[right];

                if(total == 0){
                    result.Add(new List<int>() {nums[i], nums[left], nums[right]});
                    left++;
                    right--;
                    while(left < right && nums[left] == nums[left-1])
                        left++;

                }
                else if(total > 0){
                    right--;
                }
                else{
                    left++;
                }
            }

        }
        return result;
    }
}
