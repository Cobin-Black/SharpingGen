using System;

public static class Solution
{
    public static (int count, int sides, int modifier) ParseDice(string notation)
    {
        if (notation == null) throw new FormatException("notation is null");

        string s = notation.Trim();
        if (s.Length == 0) throw new FormatException("notation is empty");

        // Find the 'd'/'D' separator
        int dIndex = -1;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == 'd' || c == 'D')
            {
                dIndex = i;
                break;
            }
        }
        if (dIndex == -1) throw new FormatException("missing 'd'");

        // Count part = s[0..dIndex)
        string countPart = s.Substring(0, dIndex);
        int count;
        if (countPart.Length == 0)
        {
            count = 1;
        }
        else
        {
            if (!TryParseInt(countPart, out count)) throw new FormatException("invalid count");
        }

        // After d: sides then optional +N / -N
        string rest = s.Substring(dIndex + 1);
        if (rest.Length == 0) throw new FormatException("missing sides");

        int modifier = 0;
        string sidesPart;
        int signIndex = -1;
        for (int i = 0; i < rest.Length; i++)
        {
            char c = rest[i];
            if (c == '+' || c == '-')
            {
                signIndex = i;
                break;
            }
        }

        if (signIndex == -1)
        {
            sidesPart = rest;
        }
        else
        {
            sidesPart = rest.Substring(0, signIndex);
            string modPart = rest.Substring(signIndex);
            if (!TryParseInt(modPart, out modifier)) throw new FormatException("invalid modifier");
        }

        if (sidesPart.Length == 0) throw new FormatException("missing sides");
        if (!TryParseInt(sidesPart, out int sides)) throw new FormatException("invalid sides");

        if (count < 1 || count > 100) throw new FormatException("count out of range");
        if (sides < 2 || sides > 1000) throw new FormatException("sides out of range");

        return (count, sides, modifier);
    }

    private static bool TryParseInt(string text, out int value)
    {
        if (text.Length == 0) { value = 0; return false; }
        int i = 0;
        bool negative = false;
        if (text[0] == '+') i = 1;
        else if (text[0] == '-') { negative = true; i = 1; }
        if (i >= text.Length) { value = 0; return false; }

        long acc = 0;
        for (; i < text.Length; i++)
        {
            char c = text[i];
            if (c < '0' || c > '9') { value = 0; return false; }
            acc = acc * 10 + (c - '0');
            if (acc > int.MaxValue) { value = 0; return false; }
        }
        value = negative ? (int)(-acc) : (int)acc;
        return true;
    }
}