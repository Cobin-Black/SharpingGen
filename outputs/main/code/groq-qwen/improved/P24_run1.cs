using System;

public static class Solution
{
    public static string FormatGold(long amount)
    {
        if (amount < 1000) return amount.ToString();

        bool negative = amount < 0;
        long value = negative ? -amount : amount;

        long scaled;
        string suffix;
        if (value < 1_000_000)
            (scaled, suffix) = (value / 1000, "k");
        else if (value < 1_000_000_000)
            (scaled, suffix) = (value / 1_000_000, "M");
        else
            (scaled, suffix) = (value / 1_000_000_000, "B");

        long whole = scaled / 10;
        long digit = scaled % 10;
        string text = digit == 0 ? $"{whole}" : $"{whole}.{digit}";

        return negative ? "-" + text + suffix : text + suffix;
    }
}