using System;
using System.Collections.Generic;
using System.IO;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();
        if (text == null) return result;

        using (var reader = new StringReader(text))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string trimmedStart = line.TrimStart();
                if (trimmedStart.Length == 0 || trimmedStart.StartsWith('#'))
                {
                    continue;
                }

                int equalsIndex = line.IndexOf('=');
                if (equalsIndex < 0)
                {
                    continue;
                }

                string key = line.Substring(0, equalsIndex).Trim();
                if (key.Length == 0)
                {
                    continue;
                }

                string value = line.Substring(equalsIndex + 1).Trim();
                result[key] = value;
            }
        }

        return result;
    }
}