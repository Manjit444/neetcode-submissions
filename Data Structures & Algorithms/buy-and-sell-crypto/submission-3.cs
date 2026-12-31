public class Solution {
    public int MaxProfit(int[] prices) {
        int sol =0;
        int minPrice = prices[0];
        for(int  i=0;i<prices.Length;i++){
            int left =i+1;
            
            while(left<prices.Length && prices[i]<=minPrice){
                sol = Math.Max(sol,prices[left]-prices[i]);
                minPrice = Math.Min(minPrice, prices[left]);
                left++;
            }
            
        }
        return sol;
    }
}
