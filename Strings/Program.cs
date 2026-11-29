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

LongestCommonPrefixString lcps = new LongestCommonPrefixString();
string[] prefixTest = { "flower", "flow", "flight" };
string commonPrefix = lcps.LongestCommonPrefix(prefixTest);
Console.WriteLine(commonPrefix);
    
BasicBinarySearch bbs = new BasicBinarySearch();
int[] searchTest = { 1, 2, 3, 4, 5 };
int target = 3;
int searchResult = bbs.BinarySearch(searchTest, target);
Console.WriteLine(searchResult);

// Test case where the target is not in the array
target = 6;
searchResult = bbs.BinarySearch(searchTest, target);
Console.WriteLine(searchResult);