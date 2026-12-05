using System;

public static class Solution
{
    public static decimal ApplyDiscount(decimal price, int percent)
    {
        if (percent < 0) percent = 0;
        if (percent > 100) percent = 100;

        decimal discounted = price * (100m - percent) / 100m;

        // Round to 2 decimal places, halves away from zero.
        // decimal * an integer is exact (no float error), so MidpointRounding.AwayFromZero is reliable.
        return Math.Round(discounted, 2, MidpointRounding.AwayFromZero);
    }
}