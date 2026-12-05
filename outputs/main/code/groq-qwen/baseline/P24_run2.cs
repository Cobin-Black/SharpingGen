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

        // Determine magnitude and divisor
        long divisor;
        string suffix;

        if (amount < 1_000_000)
        {
            divisor = 1_000;
            suffix = "k";
        }
        else if (amount < 1_000_000_000)
        {
            divisor = 1_000_000;
            suffix = "M";
        }
        else
        {
            divisor = 1_000_000_000;
            suffix = "B";
        }

        long integerPart = amount / divisor;
        long remainder = amount % divisor;

        // One decimal digit, truncated
        long decimalDigit = (remainder * 10) / divisor;

        string result;
        if (decimalDigit == 0)
        {
            result = integerPart.ToString() + suffix;
        }
        else
        {
            result = integerPart.ToString() + "." + decimalDigit.ToString() + suffix;
        }

        return result;
    }
}