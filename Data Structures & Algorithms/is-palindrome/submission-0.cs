public class Solution {

    public bool IsPalindrome(string s) 
    {
        return IsPalindromeAux(Alphanumeric(s));
    }

    private string Alphanumeric(string s)
    {
        string result = string.Empty;
        foreach(char c in s)
        {
            if(!Char.IsLetterOrDigit(c))
            {
                continue;
            }

            result += c;
        }

        return result.ToLower();
    }

    private bool IsPalindromeAux(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        while(left < right)
        {
            if(s[left] != s[right])
            {
                return false;
            }
            left++;
            right--;
        }

        return true;
    }
}
