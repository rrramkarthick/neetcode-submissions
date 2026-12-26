public class Solution {
    public bool hasDuplicate(int[] nums) {
        // for(int i=0; i < nums.Length; i++){
        //     for(int j=i; j < nums.Length; j++){
        //         if(i==j){
        //             continue;
        //         }
        //         if(nums[i] == nums[j]){
        //             return true;
        //         }
        //     }
        // }
        // return false;
        // var hashset = new HashSet<int>(nums);
        // if(hashset.Count != nums.Length){
        //     return true;
        // }
        // return false;
        var hashset = new HashSet<int>();
        for(int i=0; i< nums.Length; i++){
            if(!hashset.Add(nums[i])){
                return true;
            }
        }
        return false;
    }
}