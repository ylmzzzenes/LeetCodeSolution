namespace LeetCodeSolution.Random
{
    public class _23
    {
        public ListNode MergeKLists(ListNode[] lists)
        {
            PriorityQueue<ListNode, int> pq = new();

            foreach (ListNode node in lists)
            {
                if (node != null)
                    pq.Enqueue(node, node.val);
            }

            ListNode dummy = new ListNode(0);
            ListNode current = dummy;

            while (pq.Count > 0)
            {
                ListNode node = pq.Dequeue();

                current.next = node;
                current = current.next;

                if (node.next != null)
                {
                    pq.Enqueue(node.next, node.next.val);
                }
            }

            return dummy.next;
        }
    }
}
