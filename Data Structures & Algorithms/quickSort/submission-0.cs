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
    public List<Pair> QuickSort(List<Pair> pairs) 
    {
        return QuickSortHelper(pairs, 0, pairs.Count - 1);
    }

    private List<Pair> QuickSortHelper(List<Pair> pairs, int s, int e)
    {
        if(e - s + 1 <= 1)
        {
            return pairs;
        }

        Pair pivot = pairs[e];
        int index = s;
        for(int i = s; i < e; i++)
        {
            if(pairs[i].Key < pivot.Key)
            {
                (pairs[i], pairs[index]) = (pairs[index], pairs[i]);
                index++;
            }
        }

        pairs[e] = pairs[index];
        pairs[index] = pivot;

        QuickSortHelper(pairs, s, index - 1);
        QuickSortHelper(pairs, index + 1, e);

        return pairs;
    }
}
