using System;
using System.Collections.Generic;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();
        if (text == null) return result;

        // Split on \n or \r\n
        string[] lines = text.Split('\n');
        foreach (string rawLine in lines)
        {
            // Strip a trailing \r (from \r\n line endings)
            string line = rawLine;
            if (line.Length > 0 && line[line.Length - 1] == '\r')
                line = line.Substring(0, line.Length - 1);

            string trimmed = line.Trim();

            // Ignore blank lines
            if (trimmed.Length == 0) continue;

            // Ignore comment lines (first non-space char is '#')
            if (trimmed[0] == '#') continue;

            // Must contain '='
            int eq = line.IndexOf('=');
            if (eq < 0) continue;

            string key = line.Substring(0, eq).Trim();
            string value = line.Substring(eq + 1).Trim();

            // Ignore lines with an empty key
            if (key.Length == 0) continue;

            result[key] = value; // last value wins
        }

        return result;
    }
}