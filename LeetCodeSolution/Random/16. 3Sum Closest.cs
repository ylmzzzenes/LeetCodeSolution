namespace LeetCodeSolution.Random
{
    public class _16
    {
        public int ThreeSumClosest(int[] nums, int target)
        {
            Array.Sort(nums);
            int bestSum = int.MaxValue;
            for (int i = 0; i < nums.Length - 2; i++)
            {
                int left = i + 1;
                int right = nums.Length - 1;

                while (left < right)
                {
                    int closestSum = nums[i] + nums[left] + nums[right];

                    if (closestSum == target)
                        return closestSum;

                    if(Math.Abs(closestSum - target ) < Math.Abs(bestSum - target))
                        bestSum = closestSum;

                    if (closestSum < target)
                        left++;
                    else
                        right--;

                }
            }
            return bestSum;
        }
    }
}
