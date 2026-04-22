public class Solution 
{
    public List<List<string>> GroupAnagrams(string[] strs) 
    {
        List<List<string>> result = new();
        Dictionary<string, List<string>> map = new();

        foreach(string s in strs)
        {
            char[] sortedString = s.ToCharArray();
            Array.Sort(sortedString);
            string key = new string(sortedString);
            if(map.ContainsKey(key))
            {
                map[key].Add(s);
            }
            else
            {
                map.Add(key, new List<string> {s});
            }
        }

        foreach(KeyValuePair<string, List<string>> kvp in map)
        {
            result.Add(kvp.Value);
        }

        return result;

    }
}
