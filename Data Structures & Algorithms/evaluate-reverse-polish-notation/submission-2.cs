public class Solution {
    public int EvalRPN(string[] tokens) {
        Stack<int> stck = new();
        foreach(var v in tokens){
            if(v == "+" || v == "-" || v == "*" || v == "/" ){
                int one = stck.Pop();
                int two = stck.Pop();
                if(v=="+")
                    stck.Push(one+two);
                else if(v == "-")
                    stck.Push(two - one);
                else if(v == "*")
                    stck.Push(one*two);
                else if(v == "/")
                    stck.Push(two/one);
            }
            else
                stck.Push(int.Parse(v));
        }
        return stck.Pop();
    }
}
