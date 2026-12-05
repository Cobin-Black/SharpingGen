using System;
using System.Text;

public static class Solution
{
    public static string ToRoman(int number)
    {
        if (number < 1 || number > 3999) throw new ArgumentOutOfRangeException(nameof(number));
        var sb = new StringBuilder();
        AppendValue(sb, number, 1000, "M");
        AppendValue(sb, number, 900, "CM");
        AppendValue(sb, number, 500, "D");
        AppendValue(sb, number, 400, "CD");
        AppendValue(sb, number, 100, "C");
        AppendValue(sb, number, 90, "XC");
        AppendValue(sb, number, 50, "L");
        AppendValue(sb, number, 40, "XL");
        AppendValue(sb, number, 10, "X");
        AppendValue(sb, number, 9, "IX");
        AppendValue(sb, number, 5, "V");
        AppendValue(sb, number, 4, "IV");
        AppendValue(sb, number, 1, "I");
        return sb.ToString();
    }

    private static void AppendValue(StringBuilder sb, int n, int value, string symbol)
    {
        while (n >= value)
        {
            sb.Append(symbol);
            n -= value;
        }
    }
}