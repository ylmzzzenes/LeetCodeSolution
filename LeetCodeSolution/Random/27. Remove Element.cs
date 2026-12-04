namespace LeetCodeSolution.Random
{
    public class _27
    {
        public int RemoveElement(int[] nums, int val)
        {
            int write = 0;

            for(int read = 0; read < nums.Length; read++)
            {
                if (nums[read] != val)
                {
                    nums[write] = nums[read];
                    write++;
                }
            }

            return write;
        }
    }
}
