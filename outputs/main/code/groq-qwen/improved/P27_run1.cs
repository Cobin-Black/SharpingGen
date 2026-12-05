using System;

public static class Solution
{
    public static bool IsValidPlayerName(string name)
    {
        if (name == null) return false;
        if (name.Length < 3 || name.Length > 16) return false;

        char first = name[0];
        if (!IsLetter(first)) return false;

        for (int i = 1; i < name.Length; i++)
        {
            char c = name[i];
            if (!IsLetter(c) && !IsDigit(c) && c != '_') return false;
        }
        return true;
    }

    private static bool IsLetter(char c)
    {
        return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
    }

    private static bool IsDigit(char c)
    {
        return c >= '0' && c <= '9';
    }
}