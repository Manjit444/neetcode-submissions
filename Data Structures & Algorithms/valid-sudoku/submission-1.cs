public class Solution {
    public bool IsValidSudoku(char[][] board) {
        bool isValid = true;
        //rows
        for(int i =0; i<9;i++){
            isValid = IsValid(board[i]);
            if(!isValid)
                break;
        }

        if(isValid){
            for(int r = 0;r<9;r++){
                char[] col = new char[9];
                for(int c = 0;c<9;c++){
                    col[c] = board[c][r];
                }
                isValid = IsValid(col);
                if(!isValid)
                    break;
            }
        }
        if (isValid) {
    for (int i = 0; i < 9; i += 3) {          // box start row: 0, 3, 6
        for (int j = 0; j < 9; j += 3) {      // box start col: 0, 3, 6
            char[] arr = new char[9];
            int k = 0;                         // position in arr
            for (int r = i; r < i + 3; r++) {
                for (int c = j; c < j + 3; c++) {
                    arr[k++] = board[r][c];
                }
            }
            if (!IsValid(arr)) return false;
        }
    }
}
        return isValid;
    }

    public bool IsValid(char[] batch){
        Dictionary<char, int> dict = new();
        for(int i = 0;i< batch.Length;i++){
            char ch = batch[i];
        if (ch == '.') continue;          // skip empty cells
        if (dict.ContainsKey(ch))         // seen before → duplicate
            return false;
        dict[ch] = 1;       
        }
        return true;
    }
}
