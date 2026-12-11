namespace LeetCodeSolution.Random
{
    public class _10
    {
        public bool IsMatch(string s, string p)
        {
            bool?[,] memo = new bool?[s.Length + 1, p.Length + 1];
            return Match(0, 0);
            bool Match(int i, int j)
            {
                if (j == p.Length)
                    return i == s.Length;
                if (memo[i, j].HasValue)
                    return memo[i, j].Value;

                bool firstMatch = (i < s.Length && (s[i] == p[j] || p[j] == '.'));
                
                if (j + 1 < p.Length && p[j + 1] == '*')
                {
                    bool result = Match(i, j + 2) || (firstMatch && Match(i + 1, j));
                    memo[i, j] = result;
                    return result;
                }
                else
                {
                    bool result = firstMatch && Match(i + 1, j + 1);
                    memo[i, j] = result;
                    return result;
                }
            }

        }
    }
}
