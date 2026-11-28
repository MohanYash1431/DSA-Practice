public class LengthOfLastWord
{
    public int LengthOfLastWordInString(string s)
    {
        int length = 0;

        int i = s.Length - 1;

        while(i >= 0 && s[i] == ' ')
        {
            i--;
        }

        while( i >= 0 && s[i] != ' ')
        {
            i--;
            length++;
        }

        return length;
    }
}