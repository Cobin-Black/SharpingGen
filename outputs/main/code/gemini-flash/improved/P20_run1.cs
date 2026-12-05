using System;

public static class Solution
{
    public static decimal ApplyDiscount(decimal price, int percent)
    {
        int clampedPercent = Math.Clamp(percent, 0, 100);
        decimal discountedPrice = price * (100m - clampedPercent) / 100m;
        return Math.Round(discountedPrice, 2, MidpointRounding.AwayFromZero);
    }
}