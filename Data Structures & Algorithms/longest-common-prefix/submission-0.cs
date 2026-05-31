public class Solution 
{
    public string LongestCommonPrefix(string[] strs) 
    {
        int minStringLength = int.MaxValue;
        string maxPrefix = string.Empty;
        foreach(string s in strs)
        {
            if(s.Length < minStringLength)
            {
                minStringLength = s.Length;
            }
        }

        for(int i = 0; i < minStringLength; i++)
        {
            for(int j = 0; j < strs.Length - 1; j++)
            {
                if(strs[j][i] != strs[j+1][i])
                {
                    return maxPrefix;
                }
            }
            maxPrefix += strs[0][i];
        }

        return maxPrefix;
    }
}