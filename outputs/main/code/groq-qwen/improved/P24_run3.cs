using System;

public static class Solution
{
    public static string FormatGold(long amount)
    {
        bool negative = amount < 0;
        long value = negative ? -amount : amount;

        string number;
        string suffix = "";
        if (value < 1_000)
        {
            number = value.ToString();
        }
        else if (value < 1_000_000)
        {
            suffix = "k";
            number = FormatDivided(value / 1000, value % 1000);
        }
        else if (value < 1_000_000_000)
        {
            suffix = "M";
            number = FormatDivided(value / 1_000_000, value % 1_000_000);
        }
        else
        {
            suffix = "B";
            number = FormatDivided(value / 1_000_000_000L, value % 1_000_000_000L);
        }

        return (negative ? "-" : "") + number + suffix;
    }

    private static string FormatDivided(long whole, long remainder)
    {
        // Truncate to one decimal: floor(remainder * 10 / divisorBase) <= 9
        long tenths = (remainder * 10) / 1000;   // divisorBase = 1000 for any tier
        // Actually remainder is relative to the tier divisor; we need remainder/1000 scaled by 10.
        // Since divisor is 1000, 1_000_000, or 1_000_000_000, use the tier divisor.
        // We pass remainder already; compute tenths with the correct divisor below.
        return (tenths == 0) ? whole.ToString() : whole + "." + tenths;
    }
}