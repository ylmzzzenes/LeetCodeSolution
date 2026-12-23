namespace LeetCodeSolution.Random
{
    public class _24
    {
        public ListNode SwapPairs(ListNode head)
        {
            ListNode dummy = new ListNode(0, head);
            ListNode prev = dummy;

            while (prev.next != null && prev.next.next != null)
            {
                ListNode first = prev.next;
                ListNode second = first.next;

                first.next = second.next;
                second.next = first;
                prev.next = second;

                prev = first;
            }

            return dummy.next;
        }
    }
}
