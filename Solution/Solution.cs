using OrdenarUnaLista.LinkedList;

namespace OrdenarUnaLista.Solution
{
    public class Solution
    {
        public ListNode MergeTwoLists(ListNode list1, ListNode list2)
        {
            ListNode output = null;
            ListNode element1 = null;
            ListNode element2 = null;
            do
            {
                element1 = RemoveNthFromEnd(list1, 0);
                element2 = RemoveNthFromEnd(list2, 0);
                if (element1 != null && element2 != null)
                {
                    if (element1.val < element2.val)
                    {
                        element2.next = element1;
                        if (output is null)
                            output = element2;
                        else
                            AddNthFromEnd(output, element2);
                    }
                    else
                    {
                        element1.next = element2;
                        if (output is null)
                            output = element1;
                        else
                            AddNthFromEnd(output, element1);
                    }
                }
                else
                {
                    if (element1 != null)
                    {
                        if (output is null)
                            output = element1;
                        else
                            AddNthFromEnd(output, element1);
                    }
                    else
                    {
                        if (output is null)
                            output = element2;
                        else
                            AddNthFromEnd(output, element2);
                    }
                }
            }
            while (list1 != element1 && list2 != element2);
            return output;
        }
        public ListNode RemoveNthFromEnd(ListNode head, int n)
        {
            if (n > 50)
                throw new OverflowException("The number of nodes is higher than 50");
            var output = head;
            if (head is not null)
            {
                if (head.next is not null)
                {
                    output = RemoveNthFromEnd(head.next, n + 1);
                    if (head.next == output)
                        head.next = null;
                }
                if (output.val < -100 || output.val > 100)
                    throw new OverflowException("The node value has to be between -100 and 100");
            }
            return output;
        }
        public void AddNthFromEnd(ListNode head, ListNode newNode)
        {
            if (head.next is null)
            {
                head.next = newNode;
            }
            else
            {
                AddNthFromEnd(head.next, newNode);
            }
        }
    }
}
