using System;

public static class Solution
{
    public static (int count, int sides, int modifier) ParseDice(string notation)
    {
        if (notation == null)
            throw new FormatException("Dice notation must not be null.");

        string s = notation.Trim();
        if (s.Length == 0)
            throw new FormatException("Dice notation must not be empty.");

        int dIndex = -1;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == 'd' || s[i] == 'D')
            {
                dIndex = i;
                break;
            }
        }

        if (dIndex < 0)
            throw new FormatException("Dice notation must contain a 'd' or 'D' separator.");

        string countPart = s.Substring(0, dIndex);
        string rest = s.Substring(dIndex + 1);

        int count;
        if (countPart.Length == 0)
        {
            count = 1;
        }
        else
        {
            if (!TryParseInt(countPart, out count))
                throw new FormatException("Invalid count in dice notation.");
        }

        int modifier = 0;
        int sidesEnd = 0;
        for (int i = 0; i < rest.Length; i++)
        {
            char c = rest[i];
            if (c == '+' || c == '-')
            {
                sidesEnd = i;
                break;
            }
            if (c < '0' || c > '9')
                throw new FormatException("Invalid sides in dice notation.");
            sidesEnd = i + 1;
        }

        if (sidesEnd == 0)
            throw new FormatException("Sides must be specified in dice notation.");

        string sidesPart = rest.Substring(0, sidesEnd);
        int sides;
        if (!TryParseInt(sidesPart, out sides))
            throw new FormatException("Invalid sides in dice notation.");

        if (sidesEnd < rest.Length)
        {
            string modPart = rest.Substring(sidesEnd);
            if (modPart.Length == 0)
                throw new FormatException("Invalid modifier in dice notation.");
            char sign = modPart[0];
            if (sign != '+' && sign != '-')
                throw new FormatException("Invalid modifier in dice notation.");
            string modNum = modPart.Substring(1);
            if (modNum.Length == 0)
                throw new FormatException("Invalid modifier in dice notation.");
            int modValue;
            if (!TryParseInt(modNum, out modValue))
                throw new FormatException("Invalid modifier in dice notation.");
            modifier = sign == '-' ? -modValue : modValue;
        }

        if (count < 1 || count > 100)
            throw new FormatException("Count must be between 1 and 100.");
        if (sides < 2 || sides > 1000)
            throw new FormatException("Sides must be between 2 and 1000.");

        return (count, sides, modifier);
    }

    private static bool TryParseInt(string text, out int value)
    {
        if (text.Length == 0)
        {
            value = 0;
            return false;
        }
        int v = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c < '0' || c > '9')
            {
                value = 0;
                return false;
            }
            int digit = c - '0';
            if (v > (int.MaxValue - digit) / 10)
            {
                value = 0;
                return false;
            }
            v = v * 10 + digit;
        }
        value = v;
        return true;
    }
}