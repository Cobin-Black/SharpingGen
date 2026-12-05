using System;
using System.Collections.Generic;

public static class Solution
{
    public static Dictionary<string, string> ParseSaveData(string text)
    {
        var result = new Dictionary<string, string>();
        
        if (text == null)
            return result;
        
        // Split by \n or \r\n
        // We can split by \r\n first, then by \n, but a simpler approach:
        // Replace \r\n with \n, then split by \n
        string normalized = text.Replace("\r\n", "\n");
        string[] lines = normalized.Split('\n');
        
        foreach (string rawLine in lines)
        {
            // Trim whitespace for checking purposes
            string trimmed = rawLine.Trim();
            
            // Skip blank lines
            if (trimmed.Length == 0)
                continue;
            
            // Skip comment lines (first non-space character is '#')
            if (trimmed[0] == '#')
                continue;
            
            // Find the first '='
            int eqIndex = trimmed.IndexOf('=');
            if (eqIndex < 0)
                continue;
            
            // Split at the first '='
            string key = trimmed.Substring(0, eqIndex).Trim();
            string value = trimmed.Substring(eqIndex + 1).Trim();
            
            // Skip lines with empty key
            if (key.Length == 0)
                continue;
            
            // Last value wins
            result[key] = value;
        }
        
        return result;
    }
}