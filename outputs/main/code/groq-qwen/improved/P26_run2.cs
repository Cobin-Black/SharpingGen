using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return new List<string>();

        var tokens = new List<string>();
        int i = 0;
        int n = input.Length;

        while (i < n)
        {
            // Skip whitespace
            while (i < n && char.IsWhiteSpace(input[i])) i++;
            if (i >= n) break;

            string token;
            if (input[i] == '"')
            {
                i++; // skip opening quote
                int start = i;
                while (i < n && input[i] != '"') i++;
                if (i >= n) throw new FormatException("Unclosed quote in command line.");
                token = input.Substring(start, i - start);
                i++; // skip closing quote
            }
            else
            {
                int start = i;
                while (i < n && !char.IsWhiteSpace(input[i])) i++;
                token = input.Substring(start, i - start);
            }

            if (tokens.Count == 0)
                tokens.Add(token.ToLower());
            else
                tokens.Add(token);
        }

        return tokens;
    }
}