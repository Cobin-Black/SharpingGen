using System;
using System.Collections.Generic;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();
        if (text == null) return result;

        string[] lines = text.Split('\n');
        foreach (string rawLine in lines)
        {
            string line = rawLine.TrimEnd('\r');

            // Skip blank lines
            if (string.IsNullOrWhiteSpace(line)) continue;

            // Skip comment lines (first non-space char is '#')
            int firstNonSpace = 0;
            while (firstNonSpace < line.Length && char.IsWhiteSpace(line[firstNonSpace]))
                firstNonSpace++;
            if (firstNonSpace < line.Length && line[firstNonSpace] == '#') continue;

            // Find the first '='
            int eqIndex = line.IndexOf('=');
            if (eqIndex < 0) continue;

            string key = line.Substring(0, eqIndex).Trim();
            if (key.Length == 0) continue;

            string value = line.Substring(eqIndex + 1).Trim();
            result[key] = value; // last value wins
        }

        return result;
    }
}