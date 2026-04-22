public class Solution 
{
    public bool IsAnagram(string s, string t) 
    {
        if(s.Length != t.Length)
        {
            return false;
        }

        Dictionary<char, int> characters = new();
        foreach(char c in s)
        {
            if(characters.ContainsKey(c))
            {
                characters[c]++;
            }
            else
            {
                characters.Add(c, 1);
            }
        }

        foreach(char c in t)
        {
            if(!characters.ContainsKey(c) || characters[c] <= 0)
            {
                return false;
            }
            characters[c]--;
        }

        return true;
    }
}
