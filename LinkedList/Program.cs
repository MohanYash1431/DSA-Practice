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

        // MiddleOfTheLinkedListBruteForce solution = new MiddleOfTheLinkedListBruteForce();
        // ListNode middle = solution.MiddleNode(head);
        // Console.WriteLine(middle.val); // Output should be 3

        //Detect cycle in linked list
        // DetectCycleInLinkedListBruteForce cycleDetector = new DetectCycleInLinkedListBruteForce();
        // bool hasCycle = cycleDetector.HasCycle(head);
        // Console.WriteLine(hasCycle); // Output should be false

        //Detect cycle in linked list using optimal solution
        // DetectCycleInLinkedListOptimal optimalCycleDetector = new DetectCycleInLinkedListOptimal();
        // bool hasCycleOptimal = optimalCycleDetector.HasCycle(head);
        // Console.WriteLine(hasCycleOptimal); // Output should be false

        // Add two numbers represented by linked lists
        // ListNode l1 = new ListNode(2);
        // l1.next = new ListNode(4);
        // l1.next.next = new ListNode(3);

        // ListNode l2 = new ListNode(5);
        // l2.next = new ListNode(6);
        // l2.next.next = new ListNode(4);

        // AddTwoNumbersLisnkedList adder = new AddTwoNumbersLisnkedList();
        // ListNode result = adder.AddTwoNumbers(l1, l2);
        // while(result != null)
        // {
        //     Console.Write(result.val + " ");
        //     result = result.next;
        // }
        // Output should be 7 0 8

        // Get intersection node of two linked lists
        ListNode headA = new ListNode(1);
        headA.next = new ListNode(2);
        ListNode headB = new ListNode(3);
        headB.next = headA.next; // Intersection at node with value 2

        GetIntersectionNodeBruteForce intersectionFinder = new GetIntersectionNodeBruteForce();
        ListNode intersection = intersectionFinder.GetIntersectionNode(headA, headB);
        Console.WriteLine(intersection.val); // Output should be 2
    }
}