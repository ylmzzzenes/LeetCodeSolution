namespace LeetCodeSolution.Random
{
    public class _36
    {
        public bool IsValidSudoku(char[][] board)
        {
            HashSet<char>[] rows = new HashSet<char>[9];
            HashSet<char>[] cols = new HashSet<char>[9];
            HashSet<char>[] boxes = new HashSet<char>[9];

            for (int i = 0; i < 9; i++)
            {
                rows[i] = new HashSet<char>();
                cols[i] = new HashSet<char>();
                boxes[i] = new HashSet<char>();
            }

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    char number = board[i][j];

                    if (number == '.')
                        continue;

                    int boxIndex = (i / 3) * 3 + (j / 3);

                    if (!rows[i].Add(number) ||
                        !cols[j].Add(number) ||
                        !boxes[boxIndex].Add(number))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
