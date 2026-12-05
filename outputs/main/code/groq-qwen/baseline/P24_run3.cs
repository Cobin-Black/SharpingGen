using System;

public static class Solution
{
    public static string FormatGold(long amount)
    {
        if (amount < 0)
        {
            return "-" + FormatGold(-amount);
        }

        if (amount < 1000)
        {
            return amount.ToString();
        }

        if (amount < 1_000_000)
        {
            return FormatWithSuffix(amount, 1000, "k");
        }
        else if (amount < 1_000_000_000)
        {
            return FormatWithSuffix(amount, 1_000_000, "M");
        }
        else
        {
            return FormatWithSuffix(amount, 1_000_000_000, "B");
        }
    }

    private static string FormatWithSuffix(long amount, long divisor, string suffix)
    {
        // We want one decimal digit, truncated (not rounded).
        // Compute the value in units of divisor/10.
        // value_in_tenths = (amount * 10) / divisor  -- but careful with overflow.
        // Since amount < 10 * divisor for the next tier (except B which has no upper bound),
        // amount * 10 could overflow for very large amounts. Let's think:
        // For B: amount >= 1_000_000_000, and amount * 10 could be up to long.MaxValue * 10 which overflows.
        // Better approach: use division and modulo.
        
        long whole = amount / divisor;
        long remainder = amount % divisor;
        
        // The first decimal digit is (remainder * 10) / divisor
        long tenths = (remainder * 10) / divisor;
        
        // Check if tenths is 0
        if (tenths == 0)
        {
            return whole.ToString() + suffix;
        }
        else
        {
            return whole.ToString() + "." + tenths.ToString() + suffix;
        }
    }
}