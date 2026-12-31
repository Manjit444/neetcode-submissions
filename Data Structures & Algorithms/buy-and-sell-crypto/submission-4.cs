public class Solution {
    public int MaxProfit(int[] prices) {
        int sol = 0;
        int minDay = prices[0];
        for (int i = 0; i < prices.Length; i++) {
            minDay = Math.Min(minDay, prices[i]);
            sol = Math.Max(sol, prices[i] - minDay);
        }
        return sol;
    }
}
