using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";

        // Trim surrounding whitespace, collapse runs of internal whitespace to a single space,
        // and strip leading/trailing spaces again after collapsing.
        string trimmed = name.Trim();
        if (trimmed.Length == 0) return "";

        var sb = new StringBuilder(trimmed.Length);
        bool lastWasSpace = false;
        foreach (char c in trimmed)
        {
            if (char.IsWhiteSpace(c))
            {
                if (!lastWasSpace && sb.Length > 0)
                {
                    sb.Append(' ');
                    lastWasSpace = true;
                }
            }
            else
            {
                sb.Append(c);
                lastWasSpace = false;
            }
        }

        // Remove any trailing space that might remain
        if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
            sb.Length--;

        return sb.ToString();
    }
}