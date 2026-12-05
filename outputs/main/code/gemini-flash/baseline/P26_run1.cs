using System;
using System.Collections.Generic;
using System.Text;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new List<string>();
        }

        var result = new List<string>();
        var currentToken = new StringBuilder();
        bool inQuotes = false;
        bool tokenStarted = false;

        foreach (char c in input)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                tokenStarted = true;
            }
            else if (inQuotes)
            {
                currentToken.Append(c);
            }
            else if (char.IsWhiteSpace(c))
            {
                if (tokenStarted)
                {
                    result.Add(currentToken.ToString());
                    currentToken.Clear();
                    tokenStarted = false;
                }
            }
            else
            {
                currentToken.Append(c);
                tokenStarted = true;
            }
        }

        if (inQuotes)
        {
            throw new FormatException("Unclosed double quote in input string.");
        }

        if (tokenStarted)
        {
            result.Add(currentToken.ToString());
        }

        if (result.Count > 0)
        {
            result[0] = result[0].ToLowerInvariant();
        }

        return result;
    }
}