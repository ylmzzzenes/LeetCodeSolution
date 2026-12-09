using System.Text;

namespace LeetCodeSolution.Random
{
    public class _6
    {
        public string Convert(string s, int numRows)
        {
            int currentRow = 0;
            int direction = 1;           
            if (numRows == 1 || numRows >= s.Length)
                return s;
            StringBuilder[] rows = new StringBuilder[numRows];

            for (int i = 0; i< numRows; i++)
            {
                rows[i] = new StringBuilder();
            }

            for(int i = 0; i< s.Length; i++)
            {
                rows[currentRow].Append(s[i]);
                if(currentRow == 0)
                {
                    direction = 1;
                }
                else if( currentRow == numRows - 1)
                {
                    direction = -1;
                }

                currentRow += direction;
            }
            return string.Join("", rows);

        }
    }
}