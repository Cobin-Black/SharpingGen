using System;
using System.Text;
using System.Text.RegularExpressions;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        // 1. Handle null or whitespace-only inputs with a default display name
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Player";
        }

        // 2. Remove non-printable control characters (e.g., \0, \a, \b, etc.)
        string cleaned = Regex.Replace(name, @"[\p{C}]", "");

        // 3. Trim leading/trailing whitespace and collapse multiple consecutive whitespaces into a single space
        cleaned = Regex.Replace(cleaned.Trim(), @"\s+", " ");

        // 4. Fallback if the string becomes empty after cleaning (e.g. contained only control characters)
        return string.IsNullOrEmpty(cleaned) ? "Player" : cleaned;
    }
}