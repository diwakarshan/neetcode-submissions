public class Solution {
    public bool IsValidSudoku(char[][] board) {
            Dictionary<int,HashSet<char>> rows = new Dictionary<int, HashSet<char>>();
            Dictionary<int,HashSet<char>> cols = new Dictionary<int, HashSet<char>>();
            Dictionary<string,HashSet<char>> squares = new Dictionary<string, HashSet<char>>();
            for(int i=0;i<9;i++){
                for(int j=0;j<9;j++){
                    if(board[i][j]=='.'){
                        continue;
                    }
                    string squareKey = (i/3)+","+(j/3);
                    if ((rows.ContainsKey(i) && rows[i].Contains(board[i][j])) ||
                    (cols.ContainsKey(j) && cols[j].Contains(board[i][j])) ||
                    (squares.ContainsKey(squareKey) && squares[squareKey].Contains(board[i][j]))) {
                    return false;
                }
                    if(!rows.ContainsKey(i)){
                        rows[i] = new HashSet<char>();
                    }
                    if(!cols.ContainsKey(j)){
                        cols[j] = new HashSet<char>();
                    }
                    if(!squares.ContainsKey(squareKey)){
                        squares[squareKey] = new HashSet<char>();
                    }
                    rows[i].Add(board[i][j]);
                    cols[j].Add(board[i][j]);
                    squares[squareKey].Add(board[i][j]);
                }
            }
            return true;
    }
}
