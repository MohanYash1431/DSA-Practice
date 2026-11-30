using System.Text;

public class ValidPalindromeTwoPointer
{
     public bool IsPalindrome(string s) {
        //Clean the string and append to Stringbuilder
        //Convert StringBuilder to String
        

        StringBuilder cleaned = new StringBuilder();

        foreach(char c in s)
        {
            if(char.IsLetterOrDigit(c))
            {
                cleaned.Append(char.ToLowerInvariant(c));
            }
        }
        string str = cleaned.ToString();

        int left = 0;

        int right = str.Length - 1;

        while(left < right)
        {
            if(str[left] == str[right])
            {
                left++;
                right--;
            }
            else
            {
                return false;
            }
        }

        return true;

    }
}