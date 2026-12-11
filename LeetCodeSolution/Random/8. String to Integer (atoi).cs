namespace LeetCodeSolution.Random
{
    public class _8
    {
        public int MyAtoi(string s)
        {
            int i = 0;
            int n = s.Length;
            int sign = 1;
            int result = 0;

           while (i < n && s[i] == ' ')
            {
                i++;
            }

           if (i < n && s[i] == '-')
            {
                sign = -1;
                i++;
            }
           else if (i < n && s[i] == '+')
            {
                sign = 1;
                i++;
            }

           while (i < n && s[i] >= '0' && s[i] <= '9')
            {
                int digit = s[i] - '0';
                int limitDigit = sign == 1 ? 7 : 8;

                if(result > int.MaxValue /10 || (result == int.MaxValue / 10 && digit > limitDigit))
                {
                    return sign == 1 ? int.MaxValue : int.MinValue;
                }

                if (sign == -1 && result < int.MaxValue / 10 && digit == 8)
                {
                    return int.MinValue;
                }
                result = result * 10 + digit;
                i++;
            }
            return result * sign;
        }
        
    } 
}
