using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new List<string>();
        }

        List<string> tokens = new List<string>();
        int i = 0;
        int len = input.Length;

        while (i < len)
        {
            // Skip whitespace
            while (i < len && char.IsWhiteSpace(input[i]))
            {
                i++;
            }

            if (i >= len)
                break;

            // Check if we're starting a quoted string
            if (input[i] == '"')
            {
                i++; // skip the opening quote
                bool inQuote = true;
                StringBuilder sb = new StringBuilder();
                while (i < len)
                {
                    if (input[i] == '"')
                    {
                        i++; // skip the closing quote
                        inQuote = false;
                        break;
                    }
                    sb.Append(input[i]);
                    i++;
                }

                if (inQuote)
                {
                    throw new FormatException("Unclosed quote in command");
                }

                tokens.Add(sb.ToString());
            }
            else
            {
                // Unquoted token: read until whitespace
                int start = i;
                while (i < len && !char.IsWhiteSpace(input[i]))
                {
                    i++;
                }
                string token = input.Substring(start, i - start);
                tokens.Add(token);
            }
        }

        // Convert the first token to lower case if it exists
        if (tokens.Count > 0)
        {
            tokens[0] = tokens[0].ToLower();
        }

        return tokens;
    }
}