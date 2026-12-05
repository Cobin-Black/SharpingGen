public static class Solution
{
    public static string FormatGold(long amount)
    {
        bool isNegative = amount < 0;
        // Handle long.MinValue safely without overflow
        ulong abs = isNegative ? (ulong)(-(amount + 1)) + 1 : (ulong)amount;

        string sign = isNegative ? "-" : "";

        if (abs < 1_000)
        {
            return $"{sign}{abs}";
        }

        ulong divisor;
        string suffix;

        if (abs < 1_000_000)
        {
            divisor = 1_000;
            suffix = "k";
        }
        else if (abs < 1_000_000_000)
        {
            divisor = 1_000_000;
            suffix = "M";
        }
        else
        {
            divisor = 1_000_000_000;
            suffix = "B";
        }

        ulong whole = abs / divisor;
        ulong remainder = abs % divisor;
        ulong decDigit = (remainder * 10) / divisor; // Truncated first decimal digit

        if (decDigit == 0)
        {
            return $"{sign}{whole}{suffix}";
        }

        return $"{sign}{whole}.{decDigit}{suffix}";
    }
}