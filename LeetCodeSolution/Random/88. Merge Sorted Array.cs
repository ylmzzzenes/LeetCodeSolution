namespace LeetCodeSolution.Random
{
    public class _88
    {
        public void Merge(int[] nums1, int m, int[] nums2, int n)
        {
            int i = m - 1;
            int k = m + n - 1;
            int j = n - 1;

            while (i != -1 && j != -1)
            {
                if (nums1[i] < nums2[j])
                {
                    nums1[k] = nums2[j];
                    k--;
                    j--;
                }
                else
                {
                    nums1[k] = nums1[i];
                    i--;
                    k--;
                }
            }

            while( j>= 0)
            {
                nums1[k] = nums2[j];
                j--;
                k--;
            }

        }
    }
}
