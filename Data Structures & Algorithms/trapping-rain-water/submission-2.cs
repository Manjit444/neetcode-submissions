public class Solution {
    public int Trap(int[] height) {
        int water =0;

        int left =0;int right = height.Length-1;
        int leftMax= height[left];
        int rightMax= height[right];

        while(right>left){
            if(leftMax>rightMax){
                right--;
                var (newMax, w) = TrapFinder(rightMax, height, right);
                rightMax = newMax;
                water += w;

            }
            else{
                left++;                
                var (newMax, w) = TrapFinder(leftMax, height, left);
                leftMax = newMax;
                water += w;
            }
        }
        return water;
    }

    public (int max, int water) TrapFinder(int max, int[] height, int index){
        int peak = Math.Max(max, height[index]);
        return (peak, peak - height[index]);
    }
}
