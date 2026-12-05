using System;

public static class Solution
{
    public static bool IsValidPlayerName(string name)
    {
        // Null check
        if (name == null)
            return false;

        // Length must be between 3 and 16 characters inclusive
        if (name.Length < 3 || name.Length > 16)
            return false;

        // Must start with an ASCII letter
        if (!IsAsciiLetter(name[0]))
            return false;

        // All subsequent characters must be an ASCII letter, digit, or underscore
        for (int i = 1; i < name.Length; i++)
        {
            if (!IsAsciiValidChar(name[i]))
                return false;
        }

        return true;
    }

    private static bool IsAsciiLetter(char c)
    {
        return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
    }

    private static bool IsAsciiValidChar(char c)
    {
        return IsAsciiLetter(c) || (c >= '0' && c <= '9') || c == '_';
    }
}