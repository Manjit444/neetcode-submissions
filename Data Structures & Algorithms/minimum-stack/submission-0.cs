public class MinStack {
private Stack<int> stack ;
    public MinStack() {
       stack = new();
    }
    
    public void Push(int val) {
        stack.Push(val);
    }
    
    public void Pop() {
        stack.Pop();
    }
    
    public int Top() {
        return stack.Peek();
    }
    
    public int GetMin() {
        int mini = stack.Peek();

        foreach(int n in stack){
            mini = Math.Min(n,mini);
        }
        return mini;
    }
}
