public static class Solution
{
    public static string FormatGold(long amount)
    {
        if (amount == 0)
            return "0";

        bool isNegative = amount < 0;
        long absAmount = Math.Abs(amount);

        string suffix;
        double value;

        if (absAmount < 1000)
        {
            // Plain number, no suffix
            return (isNegative ? "-" : "") + absAmount.ToString();
        }
        else if (absAmount < 1000000)
        {
            suffix = "k";
            value = (double)absAmount / 1000.0;
        }
        else if (absAmount < 1000000000)
        {
            suffix = "M";
            value = (double)absAmount / 1000000.0;
        }
        else
        {
            suffix = "B";
            value = (double)absAmount / 1000000000.0;
        }

        // Truncate to one decimal digit
        long truncated = (long)(value * 10) / 10; // This is wrong, let me think again.
        
        // Actually, let's compute properly:
        // value * 10, floor it, then divide by 10
        long scaled = (long)Math.Floor(value * 10);
        long integerPart = scaled / 10;
        long fractionalPart = scaled % 10;

        string result;
        if (fractionalPart == 0)
        {
            result = integerPart.ToString() + suffix;
        }
        else
        {
            result = integerPart.ToString() + "." + fractionalPart.ToString() + suffix;
        }

        if (isNegative)
            result = "-" + result;

        return result;
    }
}