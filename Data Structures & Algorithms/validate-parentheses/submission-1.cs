public class Solution {
    public bool IsValid(string s) {
        char[] pos = new char[6]{'(',')','{','}','[',']'};
        Stack<char> stk = new();

        foreach(char c in s){
            if(c=='(' || c=='[' || c=='{'){
                stk.Push(c);
            }
            else if (c == ')' || c == '}' || c == ']'){
               if(stk.Count ==0) return false;

                char top = stk.Pop();
                if(!((c == ']' && top =='[') || (top == '(' && c == ')') || (top == '{' && c == '}')))
                    return false;


               }
            

                

             
        }
        return stk.Count  == 0;

    }
}
