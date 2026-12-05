public static class Solution
{
    public static bool IsValidPlayerName(string name)
    {
        if (name == null)
            return false;

        if (name.Length < 3 || name.Length > 16)
            return false;

        // First character must be a letter
        char first = name[0];
        if (!((first >= 'a' && first <= 'z') || (first >= 'A' && first <= 'Z')))
            return false;

        // Remaining characters must be ASCII letters, digits, or underscores
        for (int i = 1; i < name.Length; i++)
        {
            char c = name[i];
            if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_'))
                return false;
        }

        return true;
    }
}