using System;

public static class Solution
{
    public static decimal ApplyDiscount(decimal price, int percent)
    {
        int clamped = Math.Clamp(percent, 0, 100);
        decimal discounted = price * (1m - clamped / 100m);
        return Math.Round(discounted, 2, MidpointRounding.AwayFromZero);
    }
}