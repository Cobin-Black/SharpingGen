using System;

public static class Solution
{
    public static decimal ApplyDiscount(decimal price, int percent)
    {
        // Clamp percent to [0, 100]
        if (percent < 0)
            percent = 0;
        else if (percent > 100)
            percent = 100;

        // Calculate discounted price
        decimal discountFactor = (decimal)(100 - percent) / 100m;
        decimal discountedPrice = price * discountFactor;

        // Round to 2 decimal places with MidpointRounding.AwayFromZero
        decimal result = Math.Round(discountedPrice, 2, MidpointRounding.AwayFromZero);

        return result;
    }
}