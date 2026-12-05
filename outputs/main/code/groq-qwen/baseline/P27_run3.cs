public static class Solution
{
    public static bool IsValidPlayerName(string name)
    {
        if (name == null)
            return false;

        if (name.Length < 3 || name.Length > 16)
            return false;

        // Must start with a letter
        char first = name[0];
        if (!((first >= 'a' && first <= 'z') || (first >= 'A' && first <= 'Z')))
            return false;

        // Remaining characters must be letters, digits, or underscores
        for (int i = 1; i < name.Length; i++)
        {
            char c = name[i];
            bool isLetter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
            bool isDigit = (c >= '0' && c <= '9');
            bool isUnderscore = (c == '_');

            if (!isLetter && !isDigit && !isUnderscore)
                return false;
        }

        return true;
    }
}