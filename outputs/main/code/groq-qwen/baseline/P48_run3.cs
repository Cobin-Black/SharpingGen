using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return string.Empty;

        // Remove control characters and non-printable characters
        var sb = new StringBuilder(name.Length);
        foreach (char c in name)
        {
            // Keep only printable characters (basic ASCII printable range and common Unicode categories)
            if (char.IsControl(c))
                continue;
            sb.Append(c);
        }

        string result = sb.ToString();

        // Trim whitespace
        result = result.Trim();

        // Collapse multiple spaces into one
        while (result.Contains("  "))
        {
            result = result.Replace("  ", " ");
        }

        // Limit length to a reasonable maximum (e.g., 20 characters)
        const int MaxLength = 20;
        if (result.Length > MaxLength)
        {
            result = result.Substring(0, MaxLength).TrimEnd();
        }

        return result;
    }
}