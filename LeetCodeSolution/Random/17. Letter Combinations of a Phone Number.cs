namespace LeetCodeSolution.Random
{
    public class _17
    {
        public IList<string> LetterCombinations(string digits)
        {
            IList<string> result = new List<string>();

            if (string.IsNullOrWhiteSpace(digits))
                return result;

            result.Add("");
            Dictionary<char, string> phoneMap = new Dictionary<char, string>
            {
                {'2', "abc"},
                {'3', "def"},
                {'4', "ghi"},
                {'5', "jkl"},
                {'6', "mno"},
                {'7', "pqrs"},
                {'8', "tuv"},
                {'9', "wxyz"}
            };

            for (int i = 0; i < digits.Length; i++)
            {
                string letters = phoneMap[digits[i]];

                IList<string> newCombinations = new List<string>();

                foreach (string combination in result)
                {
                    for (int j = 0; j < letters.Length; j++)
                    {
                        newCombinations.Add(combination + letters[j]);
                    }
                    result = newCombinations;
                }
            }
            return result;
        }
    }
}
