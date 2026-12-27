public class Solution {
    public int LargestRectangleArea(int[] heights) {
        int res =0;
        var stack = new Stack<(int index, int height)>();

        for(int i =0;i<heights.Length;i++){
            int start =i;
            while(stack.Count>0 && stack.Peek().height > heights[i]){
                var poped = stack.Pop();
                res = Math.Max(res, poped.height * (i-poped.index));
                start = poped.index;
            }
            stack.Push((start, heights[i]));
        }

        foreach(var cur in stack){
            res = Math.Max(res, cur.height*(heights.Length-cur.index));
        }
        return res;
    }
}
