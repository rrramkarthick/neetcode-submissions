public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var rows = new int[9];
        var columns = new int[9];
        var subBlocks = new int[9];

        for(int i=0; i< 9; i++){
            for(int j=0; j<9; j++){
                if(board[i][j] == '.')
                    continue;

                var boxId = (i/3) * 3 + (j / 3);
                var bit = (1 << (board[i][j] - '1'));
                if((rows[i] & bit) > 0 || (columns[j] & bit) > 0 || (subBlocks[boxId] & bit) > 0)
                    return false;
                
                rows[i] |= bit;
                columns[j] |=bit;
                subBlocks[boxId] |= bit;

            }
        }

        return true;
    }
}
