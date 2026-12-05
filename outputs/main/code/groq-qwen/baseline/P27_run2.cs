using System;
using System.Text.RegularExpressions;

public static class Solution
{
    public static bool IsValidPlayerName(string name)
    {
        if (name == null)
            return false;

        if (name.Length < 3 || name.Length > 16)
            return false;

        // Must start with a letter (a-z, A-Z)
        if (!char.IsLetter(name[0]) || (name[0] < 'a' || name[0] > 'z') && (name[0] < 'A' || name[0] > 'Z'))
            return false;

        // Remaining characters must be ASCII letters, digits, or underscores
        for (int i = 1; i < name.Length; i++)
        {
            char c = name[i];
            bool isAsciiLetter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
            bool isDigit = c >= '0' && c <= '9';
            bool isUnderscore = c == '_';

            if (!isAsciiLetter && !isDigit && !isUnderscore)
                return false;
        }

        return true;
    }
}