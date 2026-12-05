using System;

public static class Solution
{
    private static readonly string[] Thousands = { "", "M", "MM", "MMM" };
    private static readonly string[] Hundreds = { "", "C", "CC", "CCC", "CD", "D", "DC", "DCC", "DCCC", "CM" };
    private static readonly string[] Tens = { "", "X", "XX", "XXX", "XL", "L", "LX", "LXX", "LXXX", "XC" };
    private static readonly string[] Units = { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };

    public static string ToRoman(int number)
    {
        if (number < 1 || number > 3999)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Number must be between 1 and 3999 inclusive.");
        }

        return Thousands[number / 1000] +
               Hundreds[(number % 1000) / 100] +
               Tens[(number % 100) / 10] +
               Units[number % 10];
    }
}