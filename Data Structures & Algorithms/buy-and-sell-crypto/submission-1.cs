public class Solution {
    public int MaxProfit(int[] prices) {
        int profit = 0;
        int buy = prices[0];

        foreach(int sell in prices) {
            profit = Math.Max(profit, sell - buy);
            buy = Math.Min(buy, sell);
        }

        return profit;
    }
}
