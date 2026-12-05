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
        int length = input.Length;

        while (i < length)
        {
            // Skip whitespace
            while (i < length && char.IsWhiteSpace(input[i]))
            {
                i++;
            }

            if (i >= length)
            {
                break;
            }

            string token;

            if (input[i] == '"')
            {
                // Quoted token
                i++; // skip opening quote
                int start = i;
                while (i < length && input[i] != '"')
                {
                    i++;
                }

                if (i >= length)
                {
                    throw new FormatException("Unclosed quote in command line.");
                }

                token = input.Substring(start, i - start);
                i++; // skip closing quote
            }
            else
            {
                // Unquoted token: read until whitespace
                int start = i;
                while (i < length && !char.IsWhiteSpace(input[i]))
                {
                    i++;
                }
                token = input.Substring(start, i - start);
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