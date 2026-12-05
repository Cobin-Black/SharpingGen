using System;

public static class Solution
{
    public static decimal ApplyDiscount(decimal price, int percent)
    {
        // Clamp percent to [0, 100]
        int clampedPercent = Math.Min(100, Math.Max(0, percent));
        
        // Calculate the discount factor
        decimal factor = 1m - (decimal)clampedPercent / 100m;
        
        // Apply the discount
        decimal discountedPrice = price * factor;
        
        // Round to 2 decimal places with MidpointRounding.AwayFromZero
        decimal result = Math.Round(discountedPrice, 2, MidpointRounding.AwayFromZero);
        
        return result;
    }
}