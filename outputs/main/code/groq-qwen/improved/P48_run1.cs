using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";

        // Trim surrounding whitespace, collapse internal runs of whitespace to a single space,
        // and strip control characters (other than the single spaces we produced).
        StringBuilder sb = new StringBuilder(name.Length);
        bool lastWasSpace = true; // leading whitespace is trimmed

        foreach (char c in name)
        {
            if (char.IsWhiteSpace(c))
            {
                if (!lastWasSpace)
                {
                    sb.Append(' ');
                    lastWasSpace = true;
                }
            }
            else if (char.IsControl(c))
            {
                // drop control characters (newlines, tabs, nulls, etc.)
            }
            else
            {
                sb.Append(c);
                lastWasSpace = false;
            }
        }

        // Drop a trailing space if the original ended in whitespace
        if (sb.Length > 0 && sb[sb.Length - 1] == ' ') sb.Length--;

        return sb.ToString();
    }
}