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
        DetectCycleInLinkedListOptimal optimalCycleDetector = new DetectCycleInLinkedListOptimal();
        bool hasCycleOptimal = optimalCycleDetector.HasCycle(head);
        Console.WriteLine(hasCycleOptimal); // Output should be false
    }
}