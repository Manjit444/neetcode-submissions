public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        int[]res = new int[temperatures.Length];
        Stack<int> stack = new();
        
        for(int i=0;i<temperatures.Length;i++){
            while(stack.Count>0 && (temperatures[i]> temperatures[stack.Peek()])){
                int lstindex = stack.Pop();
                res[lstindex] = i-lstindex;
            }
            stack.Push(i);
            
        }
        return res;}
        
    }

