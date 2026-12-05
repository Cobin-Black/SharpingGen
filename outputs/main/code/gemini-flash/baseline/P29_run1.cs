using System;
using System.Collections.Generic;
using System.IO;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();

        if (text == null)
        {
            return result;
        }

        using (var reader = new StringReader(text))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                // Ignore blank lines and comment lines (first non-space character is '#')
                string trimmedStart = line.TrimStart();
                if (trimmedStart.Length == 0 || trimmedStart.StartsWith("#"))
                {
                    continue;
                }

                // Ignore lines without '='
                int eqIndex = line.IndexOf('=');
                if (eqIndex == -1)
                {
                    continue;
                }

                // Extract and trim the key
                string key = line.Substring(0, eqIndex).Trim();
                if (string.IsNullOrEmpty(key))
                {
                    continue; // Ignore lines with an empty key
                }

                // Extract and trim the value
                string value = line.Substring(eqIndex + 1).Trim();

                // Store key-value pair; last value wins for duplicates
                result[key] = value;
            }
        }

        return result;
    }
}