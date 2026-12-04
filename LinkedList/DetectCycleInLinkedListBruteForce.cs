public class DetectCycleInLinkedListBruteForce
{
    public bool HasCycle(ListNode head) {

       HashSet<ListNode> visited = new HashSet<ListNode>();

        ListNode temp = head;

        while(temp != null)
        {
            if(visited.Contains(temp))
            {
                return true;
            }
            
            visited.Add(temp);

            temp = temp.next;
        }

        return false;
    }
}