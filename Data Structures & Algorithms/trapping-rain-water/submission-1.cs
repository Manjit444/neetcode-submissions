public class Solution {
    public int Trap(int[] height) {
        int water =0;

        int left =0;int right = height.Length-1;
        int leftMax= height[left];
        int rightMax= height[right];

        while(right>left){
            if(leftMax>rightMax){
                right--;
                rightMax = Math.Max(rightMax, height[right]);
                water+= rightMax - height[right];
            }
            else{
                left++;
                leftMax = Math.Max(leftMax,height[left]);
                water+= leftMax - height[left];
            }
        }
        return water;
    }
}
