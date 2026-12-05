using System;

public static class Solution
{
    public static string FormatGold(long amount)
    {
        bool negative = amount < 0;
        long abs = negative ? -amount : amount;
        // Guard against the edge case where amount == long.MinValue
        if (amount == long.MinValue)
        {
            // long.MinValue is about -9.22e18, which is in the billions range
            // Use unsigned arithmetic to avoid overflow
            ulong uAbs = (ulong)amount; // two's complement gives the positive magnitude
            string body = FormatMagnitude((long)(uAbs / 1_000_000_000UL), (long)(uAbs % 1_000_000_000UL), "B");
            return "-" + body;
        }

        if (abs < 1_000)
        {
            return abs.ToString();
        }
        else if (abs < 1_000_000)
        {
            long whole = abs / 1_000;
            long frac = (abs % 1_000) / 100; // truncate to one decimal
            return (negative ? "-" : "") + FormatWholeFrac(whole, frac, "k");
        }
        else if (abs < 1_000_000_000)
        {
            long whole = abs / 1_000_000;
            long frac = (abs % 1_000_000) / 100_000;
            return (negative ? "-" : "") + FormatWholeFrac(whole, frac, "M");
        }
        else
        {
            long whole = abs / 1_000_000_000;
            long frac = (abs % 1_000_000_000) / 100_000_000;
            return (negative ? "-" : "") + FormatWholeFrac(whole, frac, "B");
        }
    }

    private static string FormatWholeFrac(long whole, long frac, string suffix)
    {
        if (frac == 0)
            return whole + suffix;
        return whole + "." + frac + suffix;
    }

    private static string FormatMagnitude(long whole, long rem, string suffix)
    {
        long frac = rem / 100_000_000;
        return FormatWholeFrac(whole, frac, suffix);
    }
}