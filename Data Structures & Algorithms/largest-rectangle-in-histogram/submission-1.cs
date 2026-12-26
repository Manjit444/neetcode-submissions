public class Solution {
    public int LargestRectangleArea(int[] heights) {
        int res =0;
        var stack = new Stack<(int i, int h)>();
        for(int i=0;i<heights.Length;i++){
            int start = i;
            while(stack.Count>0 && stack.Peek().h>heights[i]){
                var(idx,he)= stack.Pop();
                res = Math.Max(res, he*(i-idx));
                start = idx;
            }
            stack.Push((start, heights[i]));
        }

        foreach(var c in stack){
            res = Math.Max(res, (c.h * (heights.Length-c.i)));
        }
        return res;
    }
}
