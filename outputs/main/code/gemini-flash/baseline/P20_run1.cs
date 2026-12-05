using System;

public static class Solution
{
    public static decimal ApplyDiscount(decimal price, int percent)
    {
        // Clamp percent to range [0, 100]
        int clampedPercent = Math.Max(0, Math.Min(100, percent));
        
        // Calculate the discounted price
        decimal discountedPrice = price * (100m - clampedPercent) / 100m;
        
        // Round to 2 decimal places with halves rounded away from zero
        return Math.Round(discountedPrice, 2, MidpointRounding.AwayFromZero);
    }
}