using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return string.Empty;
        }

        // Trim leading and trailing whitespace
        name = name.Trim();

        // Collapse multiple internal whitespace into a single space
        var sb = new StringBuilder(name.Length);
        bool previousWasWhitespace = false;

        foreach (char c in name)
        {
            if (char.IsWhiteSpace(c))
            {
                if (!previousWasWhitespace && sb.Length > 0)
                {
                    sb.Append(' ');
                    previousWasWhitespace = true;
                }
            }
            else
            {
                sb.Append(c);
                previousWasWhitespace = false;
            }
        }

        string result = sb.ToString();

        // Limit length to a reasonable maximum (e.g., 32 characters)
        if (result.Length > 32)
        {
            result = result.Substring(0, 32);
        }

        return result;
    }
}