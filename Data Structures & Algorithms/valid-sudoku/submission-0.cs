public class Solution {
    public bool IsValidSudoku(char[][] board) {
        
        var rows = new HashSet<char>[9];
        var columns = new HashSet<char>[9];
        var subBoxesDict = new Dictionary<string, HashSet<char>>();
        for(int i = 0; i < board.Length; i++){
            rows[i] = new HashSet<char>();
            for(int j=0; j < board.Length; j++){
                if(columns[j] == null)
                    columns[j] = new HashSet<char>();
                if(board[i][j] != '.'){
                    var subBoxKey = (i/3) + "." + (j /3);
                    if(!rows[i].Add(board[i][j]) || !columns[j].Add(board[i][j]))
                        return false;
                    if(!subBoxesDict.ContainsKey(subBoxKey))
                        subBoxesDict[subBoxKey] = new HashSet<char>();
                    if(!subBoxesDict[subBoxKey].Add(board[i][j]))
                        return false;
                }
            }
        }
        return true;

    }
}
