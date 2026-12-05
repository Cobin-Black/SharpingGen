using System;

public static class Solution
{
    public static decimal ApplyDiscount(decimal price, int percent)
    {
        // Clamp percent to [0, 100]
        if (percent < 0) percent = 0;
        else if (percent > 100) percent = 100;

        // Compute discounted price
        decimal discounted = price * (decimal)(100 - percent) / 100m;

        // Round to 2 decimal places, halves away from zero
        return Math.Round(discounted, 2, MidpointRounding.AwayFromZero);
    }
}