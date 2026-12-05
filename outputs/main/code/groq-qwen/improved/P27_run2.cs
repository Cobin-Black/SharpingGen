using System;

public static class Solution
{
    public static bool IsValidPlayerName(string name)
    {
        if (name == null) return false;
        if (name.Length < 3 || name.Length > 16) return false;

        char first = name[0];
        if (!((first >= 'a' && first <= 'z') || (first >= 'A' && first <= 'Z'))) return false;

        for (int i = 1; i < name.Length; i++)
        {
            char c = name[i];
            bool ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_';
            if (!ok) return false;
        }
        return true;
    }
}