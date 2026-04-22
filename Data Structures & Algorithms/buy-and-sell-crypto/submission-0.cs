public class Solution 
{
    public int MaxProfit(int[] prices) 
    {
        int maxProfit = 0;
        int left = 0;
        int right = 1;
        int n = prices.Length;

        while(right < n)
        {
            if(prices[left] < prices[right])
            {
                maxProfit = Math.Max(maxProfit, prices[right] - prices[left]);
                right++;    
            }
            else
            {
                left = right;
                right++;
            }
        }

        return maxProfit;
    }
}

// maxProfit -> 0 -> 4 -> 5 -> 6
// 10 -> 2 -> 1 -> 5 -> 6 -> 7 -> 1