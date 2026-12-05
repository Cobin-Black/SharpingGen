using System;

public static class Solution
{
    public static bool IsValidPlayerName(string name)
    {
        if (name == null) return false;
        if (name.Length < 3 || name.Length > 16) return false;

        if (!IsLetter(name[0])) return false;

        for (int i = 1; i < name.Length; i++)
        {
            char c = name[i];
            if (!IsLetter(c) && !IsDigit(c) && c != '_') return false;
        }

        return true;
    }

    private static bool IsLetter(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

    private static bool IsDigit(char c) => c >= '0' && c <= '9';
}