public class Solution 
{
    public int[] TwoSum(int[] nums, int target) 
    {
        Dictionary<int, int> targetValues = new();

        for(int i = 0; i < nums.Length; i++)
        {
            int difference = target - nums[i];

            if(targetValues.ContainsKey(difference))
            {
                return new int[] {targetValues[difference], i};
            }

            targetValues.Add(nums[i], i);
        }

        return default;
    }
}


// {value, index} -> {5, 0}
// {value, index} -> {4, 1}
// 