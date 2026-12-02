namespace LeetCodeSolution.Random
{
    public class _21
    {
        public ListNode MergeTwoLists(ListNode list1, ListNode list2)
        {
            ListNode dummy = new ListNode(0);
            ListNode current = dummy;
            
            while (list1 != null && list2 != null)
            {            
               if(list1.val <= list2.val)
                {
                    current.next = list1;
                    list1 = list1.next;
                    current = current.next;
                }
                else
                {
                    current.next = list2;
                    list2 = list2.next;
                    current = current.next;
                }
            }
            current.next = list1 ?? list2;

            return dummy.next;
        }
    }
}
