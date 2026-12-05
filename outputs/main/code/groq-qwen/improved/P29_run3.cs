using System.Collections.Generic;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();
        if (text == null) return result;

        // Normalize line endings: replace "\r\n" with "\n", then split on "\n".
        // A lone "\r" (old Mac) is also treated as a line separator for robustness.
        string normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");

        foreach (string rawLine in normalized.Split('\n'))
        {
            // Ignore blank lines (empty or whitespace-only).
            if (string.IsNullOrWhiteSpace(rawLine)) continue;

            // Ignore comment lines: first non-space character is '#'.
            if (rawLine.TrimStart().StartsWith("#")) continue;

            // Find the first '='; skip lines that do not contain one.
            int eq = rawLine.IndexOf('=');
            if (eq < 0) continue;

            // Split at the FIRST '='; values may contain additional '='.
            string key = rawLine.Substring(0, eq).Trim();
            string value = rawLine.Substring(eq + 1).Trim();

            // Skip lines with an empty key.
            if (key.Length == 0) continue;

            // Last value wins: overwrite any existing entry.
            result[key] = value;
        }

        return result;
    }
}