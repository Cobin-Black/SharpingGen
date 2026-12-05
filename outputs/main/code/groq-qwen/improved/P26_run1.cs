using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        var tokens = new List<string>();
        if (string.IsNullOrWhiteSpace(input)) return tokens;

        int i = 0;
        int n = input.Length;
        bool first = true;

        while (i < n)
        {
            // skip whitespace
            while (i < n && char.IsWhiteSpace(input[i])) i++;
            if (i >= n) break;

            if (input[i] == '"')
            {
                // quoted token
                i++;
                int start = i;
                while (i < n && input[i] != '"') i++;
                if (i >= n) throw new FormatException("Unclosed quote in command line");
                string token = input.Substring(start, i - start);
                i++; // consume closing quote
                if (first) token = token.ToLowerInvariant();
                tokens.Add(token);
                first = false;
            }
            else
            {
                // unquoted token
                int start = i;
                while (i < n && !char.IsWhiteSpace(input[i]) && input[i] != '"') i++;
                string token = input.Substring(start, i - start);
                if (first) token = token.ToLowerInvariant();
                tokens.Add(token);
                first = false;
            }
        }

        return tokens;
    }
}