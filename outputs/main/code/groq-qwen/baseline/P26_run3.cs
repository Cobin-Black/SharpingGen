using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        if (input == null || input.Trim().Length == 0)
            return new List<string>();

        List<string> tokens = new List<string>();
        int i = 0;
        int n = input.Length;

        while (i < n)
        {
            // Skip whitespace
            while (i < n && char.IsWhiteSpace(input[i]))
            {
                i++;
            }
            if (i >= n)
                break;

            string token;
            if (input[i] == '"')
            {
                // Quoted string
                i++; // skip opening quote
                StringBuilder sb = new StringBuilder();
                bool closed = false;
                while (i < n)
                {
                    if (input[i] == '"')
                    {
                        closed = true;
                        i++; // skip closing quote
                        break;
                    }
                    sb.Append(input[i]);
                    i++;
                }
                if (!closed)
                    throw new FormatException("Unclosed quote");
                token = sb.ToString();
            }
            else
            {
                // Unquoted token
                StringBuilder sb = new StringBuilder();
                while (i < n && !char.IsWhiteSpace(input[i]))
                {
                    sb.Append(input[i]);
                    i++;
                }
                token = sb.ToString();
            }

            tokens.Add(token);
        }

        // Convert the first token to lower case
        if (tokens.Count > 0)
        {
            tokens[0] = tokens[0].ToLower();
        }

        return tokens;
    }
}