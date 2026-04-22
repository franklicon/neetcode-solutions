public class Solution 
{
    public int[] TwoSum(int[] nums, int target) 
    {
        Dictionary<int, int> numToIndex = new();

        for(int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            if(numToIndex.ContainsKey(complement))
            {
                return new int[] {numToIndex[complement], i};
            }

            numToIndex.Add(nums[i], i);
        }

        return default;
    }
}


// {value, index} -> {5, 0}
// {value, index} -> {4, 1}
// 