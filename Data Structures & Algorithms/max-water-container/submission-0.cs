public class Solution {
    public int MaxArea(int[] heights) {
        int res =0;
        int left =0;
        int right = heights.Length-1;
        while(right>left){
            res = Math.Max(res, Math.Min(heights[left],heights[right])*(right-left) );
            if(heights[left]>heights[right]) right--;
            else left++;

        }
        return res;
    }
}
