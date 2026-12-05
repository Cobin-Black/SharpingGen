using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";

        // Preserve only printable ASCII letters, digits, spaces, and a small set of harmless punctuation.
        var sb = new StringBuilder(name.Length);
        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            bool ok = (c >= 'a' && c <= 'z') ||
                      (c >= 'A' && c <= 'Z') ||
                      (c >= '0' && c <= '9') ||
                      c == ' ' || c == '-' || c == '_' || c == '.';
            if (ok) sb.Append(c);
        }

        // Trim outer whitespace and collapse internal runs of spaces to a single space.
        string trimmed = sb.ToString().Trim();
        while (trimmed.Contains("  "))
            trimmed = trimmed.Replace("  ", " ");

        // Cap length at a reasonable display limit.
        if (trimmed.Length > 32) trimmed = trimmed.Substring(0, 32).TrimEnd();

        return trimmed;
    }
}