namespace LeetCodeSolution.Random
{
    public class _7
    {
        public int Reverse(int x)
        {
            // solution 1
            #region
            //if (x == int.MinValue)
            //    return 0;
            //if (x < 0)
            //{
            //    return -Reverse(-x);
            //}

            //string str = string.Empty;

            //while(x != 0)
            //{
            //    int lastDigit = x % 10;
            //    str += lastDigit.ToString();
            //    x /= 10;

            //}

            //if (int.TryParse(str, out int result))
            //    return result;
            //else
            //    return 0;
            #endregion

            // solution 2
            #region
            int reversed = 0;

            while(x != 0)
            {
                int lastDigit = x % 10;
                x /= 10;

                if (reversed > int.MaxValue / 10 || reversed < int.MinValue / 10)
                    return 0;

                reversed = reversed * 10 + lastDigit;
            }

            return reversed;
            #endregion
        }
    }
}
