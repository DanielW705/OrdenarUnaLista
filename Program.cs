using OrdenarUnaLista.LinkedList;
using OrdenarUnaLista.Solution;

public class Program
{
    private static readonly Solution _solution = new Solution();
    public static void Main(string[] args)
    {
        ListNode list1 = new ListNode(1, new ListNode(2, new ListNode(4))),
            list2 = new ListNode(1, new ListNode(3, new ListNode(4)));

        var listNodes = _solution.MergeTwoLists(list1, list2);

        Console.Write('[');
        ListNode node = null;
        while (listNodes != node)
        {
            node = _solution.RemoveNthFromEnd(listNodes, 0);
            Console.Write(node.val);
            if (node != listNodes)
                Console.Write(",");
        }
        Console.Write(']');
    }
}