// SortingApproach sa = new SortingApproach();
// string s = "anagram";
// string t = "nagaram";
// bool isAnagram = sa.IsAnagram(s, t);
// Console.WriteLine(isAnagram);

// IsPalindromeGivenString ipgs = new IsPalindromeGivenString();
// string palindromeTest = "racecar";
// bool isPalindrome = ipgs.IsPalindrome(palindromeTest);
// Console.WriteLine(isPalindrome);

// IsPalindromeBruteForce ipbf = new IsPalindromeBruteForce();
// bool isPalindromeBruteForce = ipbf.IsPalindrome(palindromeTest);
// Console.WriteLine(isPalindromeBruteForce);

// LengthOfLastWord lolw = new LengthOfLastWord();
// string lastWordTest = "Hello World";
// int lastWordLength = lolw.LengthOfLastWordInString(lastWordTest);
// Console.WriteLine(lastWordLength);

// LongestCommonPrefixString lcps = new LongestCommonPrefixString();
// string[] prefixTest = { "flower", "flow", "flight" };
// string commonPrefix = lcps.LongestCommonPrefix(prefixTest);
// Console.WriteLine(commonPrefix);
    
// ReverseStringTwoPointerApproach rstp = new ReverseStringTwoPointerApproach();
// char[] reverseTest = { 'h', 'e', 'l', 'l', 'o' };
// rstp.ReverseString(reverseTest);
// Console.WriteLine($"[{string.Join(", ", reverseTest)}]");

// Test case where the target is not in the array

ValidPalindromeTwoPointer vptp = new ValidPalindromeTwoPointer();
string palindromeTest = "racecar";
bool isPalindrome = vptp.IsPalindrome(palindromeTest);
Console.WriteLine(isPalindrome);

palindromeTest = "hello";
isPalindrome = vptp.IsPalindrome(palindromeTest);
Console.WriteLine(isPalindrome);