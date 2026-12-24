using LeetCodeSolution.LeetCode75.Linked_List;

namespace LeetCodeSolution.Random
{
    public class _25
    {
        public ListNode ReverseKGroup(ListNode head, int k)
        {
            ListNode dummy = new ListNode(0, head);
            ListNode prev = dummy;

            while (true)
            {
                ListNode kth = prev;

                for (int i = 0; i < k; i++)
                {
                    if (kth == null)
                        break;

                    kth = kth.next;
                }

                if (kth == null)
                    break;

                ListNode groupNext = kth.next;

                ListNode prevNode = groupNext;
                ListNode current = prev.next;

                while (current != groupNext)
                {
                    ListNode temp = current.next;

                    current.next = prevNode;

                    prevNode = current;
                    current = temp;
                }

                ListNode oldGroupStart = prev.next;

                prev.next = kth;
                prev = oldGroupStart;
            }

            return dummy.next;
        }
        }
    }
}
