// Definition for a pair
// public class Pair {
//     public int Key;
//     public string Value;
//
//     public Pair(int key, string value) {
//         Key = key;
//         Value = value;
//     }
// }
public class Solution {
    public List<List<Pair>> InsertionSort(List<Pair> pairs) 
    {
        int n = pairs.Count;
        List<List<Pair>> result = new();
        for(int i = 0; i < n; i++)
        {
            int j = i - 1;
            while(j >= 0 && pairs[j + 1].Key < pairs[j].Key)
            {
                (pairs[j+1], pairs[j]) = (pairs[j], pairs[j+1]);
                j--;
            }
            List<Pair> cloneL = new(pairs);
            result.Add(cloneL);
        }

        return result;
    }
}
