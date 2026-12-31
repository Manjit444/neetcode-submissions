public class Solution {
    public int MaxProfit(int[] prices) {
        int sol = 0;
        int minPrice = prices[0];
        for (int i = 0; i < prices.Length; i++) {
            minPrice = Math.Min(minPrice, prices[i]);
            sol = Math.Max(sol, prices[i] - minPrice);
        }
        return sol;
    }
}
