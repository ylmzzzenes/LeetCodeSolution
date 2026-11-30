namespace LeetCodeSolution.Random
{
    public class _495
    {
        public int FindPoisonedDuration(int[] timeSeries, int duration)
        {
            int output = 0;
          
            for(int i = 0; i < timeSeries.Length - 1; i++)
            {
                output += Math.Min(timeSeries[i + 1] - timeSeries[i], duration);
            }
            output += duration;
            return output;
        }
    }
}
