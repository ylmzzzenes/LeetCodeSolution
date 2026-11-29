namespace LeetCodeSolution.Random
{
    public class _2645
    {
        public int AddMinimum(string word)
        {
            int groups = 1;
            for (int i = 0; i < word.Length - 1; i++)
            {
                if (word[i] >= word[i + 1])
                {
                    groups++;
                }
            }

            return (groups * 3) - word.Length;
        }
    }
}
