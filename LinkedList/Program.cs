using System;

public class Program
{
    public static void Main()
    {
        // You can add test cases here to test the MiddleOfTheLinkedListBruteForce class
        ListNode head = new ListNode(1);
        head.next = new ListNode(2);
        head.next.next = new ListNode(3);
        head.next.next.next = new ListNode(4);
        head.next.next.next.next = new ListNode(5);

        MiddleOfTheLinkedListBruteForce solution = new MiddleOfTheLinkedListBruteForce();
        ListNode middle = solution.MiddleNode(head);
        Console.WriteLine(middle.val); // Output should be 3
    }
}