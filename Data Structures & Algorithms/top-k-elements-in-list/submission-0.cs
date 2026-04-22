public class Solution 
{
    public int[] TopKFrequent(int[] nums, int k) 
    {
        Dictionary<int, int> frequencies = new();
        PriorityQueue<int, int> queue = new();
        int[] result = new int[k];

        foreach(int n in nums)
        {
            frequencies.TryGetValue(n, out int count);
            frequencies[n] = count + 1;
        }

        foreach(KeyValuePair<int,int> kvp in frequencies)
        {
            queue.Enqueue(kvp.Key, - kvp.Value);
        }

        for(int i = 0; i < k; i++)
        {
            result[i] = queue.Dequeue();
        }

        return result;
    }
}