using System;
using System.Collections.Generic;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();

        if (text == null)
            return result;

        // Split by lines: handle both \n and \r\n
        string[] lines;
        if (text.Contains("\r\n"))
        {
            lines = text.Split(new[] { "\r\n" }, StringSplitOptions.None);
        }
        else
        {
            lines = text.Split(new[] { "\n" }, StringSplitOptions.None);
        }

        foreach (string line in lines)
        {
            // Trim the line for processing
            string trimmedLine = line.Trim();

            // Ignore blank lines
            if (trimmedLine.Length == 0)
                continue;

            // Ignore comment lines (first non-space character is '#')
            if (trimmedLine[0] == '#')
                continue;

            // Find the first '='
            int eqIndex = line.IndexOf('=');
            if (eqIndex < 0)
                continue;

            // Split at the first '='
            string key = line.Substring(0, eqIndex).Trim();
            string value = line.Substring(eqIndex + 1).Trim();

            // Ignore lines with empty key
            if (key.Length == 0)
                continue;

            // Last value wins
            result[key] = value;
        }

        return result;
    }
}