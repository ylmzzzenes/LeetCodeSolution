namespace LeetCodeSolution.Random
{
    public class _438
    {
        public IList<int> FindAnagrams(string s, string p)
        {
            List<int> result = new();

            if (s.Length < p.Length)
                return result;

            int[] target = new int[26];
            int[] window = new int[26];

            foreach (char c in p)
                target[c - 'a']++;

            for (int i = 0; i < s.Length; i++)
            {
                window[s[i] - 'a']++;

                if (i >= p.Length)
                    window[s[i - p.Length] - 'a']--;

                if (i >= p.Length - 1 &&
                    target.SequenceEqual(window))
                {
                    result.Add(i - p.Length + 1);
                }
            }

            return result;

        }
    }
}
