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

        List<string> tokens = new List<string>();
        StringBuilder sb = new StringBuilder();
        bool inQuote = false;
        bool hasToken = false;

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (c == '"')
            {
                inQuote = !inQuote;
                hasToken = true;
            }
            else if (char.IsWhiteSpace(c) && !inQuote)
            {
                if (hasToken)
                {
                    tokens.Add(sb.ToString());
                    sb.Clear();
                    hasToken = false;
                }
            }
            else
            {
                sb.Append(c);
                hasToken = true;
            }
        }

        if (inQuote)
        {
            throw new FormatException("Unclosed quote in command string.");
        }

        if (hasToken)
        {
            tokens.Add(sb.ToString());
        }

        if (tokens.Count > 0)
        {
            tokens[0] = tokens[0].ToLowerInvariant();
        }

        return tokens;
    }
}