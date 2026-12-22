namespace LeetCodeSolution.Random
{
    public class _29
    {
        public int Divide(int dividend, int divisor)
        {
            if (dividend == int.MinValue && divisor == -1)
                return int.MaxValue;

            long a = Math.Abs((long)dividend);
            long b = Math.Abs((long)divisor);

            bool isNegative = (dividend < 0) != (divisor < 0);

            long count = 0;

            while (a >= b)
            {
                long temp = b;
                long multiple = 1;

                while (a >= (temp << 1))
                {
                    temp <<= 1;
                    multiple <<= 1;
                }

                a -= temp;
                count += multiple;
            }

            if (isNegative)
                count = -count;

            return (int)count;
        }
    }
}
