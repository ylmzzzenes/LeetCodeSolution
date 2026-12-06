namespace LeetCodeSolution.Random
{
    public class _58
    {
        public int LengthOfLastWord(string s)
        {
           s = s.Trim();
           int length = s.Length - 1;
           while( length >= 0 && s[length] != ' ' )
           {
               length--;
           }
           return s.Length - 1 - length;
        }
    }
}
