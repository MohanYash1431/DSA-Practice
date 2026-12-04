public class ListNode
{
    public int val;
    public ListNode? next;

    public ListNode(int val)
    {
        this.val = val;
        this.next = null;
    }
}

public class MiddleOfTheLinkedListBruteForce
{
    public ListNode MiddleNode(ListNode head) {

        int count = 0;
        ListNode? temp = head;

        //find count of nodes
        while(temp != null)
        {
            count++;
            temp = temp.next;
        }  

        //Find mid
        int mid = count /2;

        ListNode middle = head;

        //iterate again from start and return mid
        for(int i = 0; i < mid; i++)
        {
            middle = middle.next!;
        }

      return middle;

    }
}   
