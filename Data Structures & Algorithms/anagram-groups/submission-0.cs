public class Solution 
{
    public List<List<string>> GroupAnagrams(string[] strs) 
    {
        Dictionary<string, List<string>> strsMap = new();
        List<List<string>> result = new();

        foreach(string s in strs)
        {
            char[] charArray = s.ToCharArray();
            Array.Sort(charArray);
            string sortedS = new string(charArray);

            if(strsMap.ContainsKey(sortedS))
            {
                strsMap[sortedS].Add(s);
            }
            else
            {
                strsMap.Add(sortedS, new List<string> {s});
            }
        }

        foreach(List<string> l in strsMap.Values)
        {
            result.Add(l);
        }
         return result;
    }
}

// <string, List<sting>>
// {
//  {act, [act, cat]}
//  {opst, [pots, tops, stop]}
//  {aht, [hat]}
// }

// m -> mlogm * (n)