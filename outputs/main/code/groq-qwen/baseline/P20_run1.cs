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
        decimal discountFactor = 1m - (decimal)percent / 100m;
        decimal discounted = price * discountFactor;

        // Round to 2 decimal places with MidpointRounding.AwayFromZero
        decimal result = Math.Round(discounted, 2, MidpointRounding.AwayFromZero);

        return result;
    }
}