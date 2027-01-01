public class Solution {
    public int MaxArea(int[] heights) {
        int l = 0;
        int r = heights.Length-1;
        int maxLiters = 0;
        while(l < r){
            var liters = (r-l)*Math.Min(heights[l], heights[r]);
            maxLiters = Math.Max(maxLiters, liters);
            if(heights[l] > heights[r])
                r--;
            else
                l++;
        }
        return maxLiters; 
    }
}
