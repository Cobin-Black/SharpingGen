using System;
using System.Globalization;

public static class Solution
{
    public static (int count, int sides, int modifier) ParseDice(string notation)
    {
        if (notation == null) throw new FormatException("notation must not be null");

        string s = notation.Trim();
        int dIndex = -1;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == 'd' || c == 'D') { dIndex = i; break; }
        }
        if (dIndex < 0) throw new FormatException("missing 'd'");

        string countStr = s.Substring(0, dIndex);
        if (!string.IsNullOrEmpty(countStr) && !AllDigits(countStr)) throw new FormatException("invalid count");
        int count = string.IsNullOrEmpty(countStr) ? 1 : int.Parse(countStr, CultureInfo.InvariantCulture);
        if (count < 1 || count > 100) throw new FormatException("count out of range");

        int restStart = dIndex + 1;
        int modStart = restStart;
        while (modStart < s.Length && (s[modStart] >= '0' && s[modStart] <= '9')) modStart++;
        string sidesStr = s.Substring(restStart, modStart - restStart);
        if (!AllDigits(sidesStr)) throw new FormatException("invalid sides");
        int sides = int.Parse(sidesStr, CultureInfo.InvariantCulture);
        if (sides < 2 || sides > 1000) throw new FormatException("sides out of range");

        int modifier = 0;
        if (modStart < s.Length)
        {
            char sign = s[modStart];
            if (sign != '+' && sign != '-') throw new FormatException("invalid modifier sign");
            string modNumStr = s.Substring(modStart + 1);
            if (!AllDigits(modNumStr)) throw new FormatException("invalid modifier");
            int modVal = int.Parse(modNumStr, CultureInfo.InvariantCulture);
            modifier = sign == '+' ? modVal : -modVal;
        }

        return (count, sides, modifier);
    }

    private static bool AllDigits(string s)
    {
        if (s.Length == 0) return false;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] < '0' || s[i] > '9') return false;
        }
        return true;
    }
}