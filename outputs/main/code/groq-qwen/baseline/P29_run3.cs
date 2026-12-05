using System;
using System.Collections.Generic;
using System.Text;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();

        if (text == null)
        {
            return result;
        }

        // Split by \r\n or \n
        // We need to handle both line endings. A common approach is to replace \r\n with \n first, then split by \n.
        string normalized = text.Replace("\r\n", "\n");
        string[] lines = normalized.Split('\n');

        foreach (string rawLine in lines)
        {
            // Trim whitespace around the entire line for checking blank/comment
            string trimmedLine = rawLine.Trim();

            // Ignore blank lines
            if (trimmedLine.Length == 0)
            {
                continue;
            }

            // Ignore lines whose first non-space character is '#'
            if (trimmedLine[0] == '#')
            {
                continue;
            }

            // Find the first '='
            int eqIndex = rawLine.IndexOf('=');
            if (eqIndex < 0)
            {
                continue;
            }

            // Split at the first '='
            string keyPart = rawLine.Substring(0, eqIndex);
            string valuePart = rawLine.Substring(eqIndex + 1);

            // Trim whitespace around key and value
            string key = keyPart.Trim();
            string value = valuePart.Trim();

            // Ignore lines with an empty key
            if (key.Length == 0)
            {
                continue;
            }

            // If key appears more than once, the last value wins
            result[key] = value;
        }

        return result;
    }
}