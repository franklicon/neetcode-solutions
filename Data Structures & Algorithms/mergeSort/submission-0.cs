// Definition for a pair.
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
    public List<Pair> MergeSort(List<Pair> pairs) 
    {
        return MergeSortHelper(pairs, 0, pairs.Count - 1);
    }

    private List<Pair> MergeSortHelper(List<Pair> pairs, int s, int e)
    {
        if(e - s + 1 <= 1)
        {
            return pairs;
        }

        int m = s + (e - s) / 2;
        MergeSortHelper(pairs, s, m);
        MergeSortHelper(pairs, m + 1, e);

        Merge(pairs, s, m, e);
        return pairs;
    }

    private void Merge(List<Pair> pairs, int s, int m, int e)
    {
        List<Pair> L = pairs.GetRange(s, m - s + 1);
        List<Pair> R = pairs.GetRange(m + 1, e - m);

        int left = 0;
        int right = 0;
        int index = s;

        while(left < L.Count && right < R.Count)
        {
            if(L[left].Key <= R[right].Key)
            {
                pairs[index] = L[left];
                left++;
            }
            else if(R[right].Key < L[left].Key)
            {
                pairs[index] = R[right];
                right++;
            }
            index++;
        }

        while(left < L.Count)
        {           
            pairs[index] = L[left];
            left++;    
            index++;    
        }

        while(right < R.Count)
        {
            pairs[index] = R[right];
            right++;  
            index++;
        }
    }
}
