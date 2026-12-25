public class Solution {
    public int MaxProfit(int[] prices) {
        int maxP = 0;
        int minB = prices[0];

        foreach (int sell in prices) {
            maxP = Math.Max(maxP, sell - minB);
            minB = Math.Min(minB, sell);
        }

        return maxP;
    }
}
