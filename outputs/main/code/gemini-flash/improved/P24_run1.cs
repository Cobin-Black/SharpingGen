using System;

public static class Solution
{
    public static string FormatGold(long amount)
    {
        if (amount == 0) return "0";

        bool isNegative = amount < 0;
        ulong abs = amount == long.MinValue 
            ? 9223372036854775808UL 
            : (ulong)(isNegative ? -amount : amount);

        string sign = isNegative ? "-" : "";

        if (abs < 1000UL)
        {
            return $"{sign}{abs}";
        }

        ulong divisor;
        ulong fracDivisor;
        string suffix;

        if (abs < 1_000_000UL)
        {
            divisor = 1000UL;
            fracDivisor = 100UL;
            suffix = "k";
        }
        else if (abs < 1_000_000_000UL)
        {
            divisor = 1_000_000UL;
            fracDivisor = 100_000UL;
            suffix = "M";
        }
        else
        {
            divisor = 1_000_000_000UL;
            fracDivisor = 100_000_000UL;
            suffix = "B";
        }

        ulong whole = abs / divisor;
        ulong frac = (abs / fracDivisor) % 10UL;

        if (frac == 0)
        {
            return $"{sign}{whole}{suffix}";
        }
        else
        {
            return $"{sign}{whole}.{frac}{suffix}";
        }
    }
}