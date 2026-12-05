using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(input)) return result;

        int i = 0;
        int n = input.Length;
        int tokenIndex = 0;

        while (i < n)
        {
            // Skip whitespace between tokens
            while (i < n && char.IsWhiteSpace(input[i])) i++;
            if (i >= n) break;

            string token;
            if (input[i] == '"')
            {
                // Quoted token
                i++; // consume opening quote
                var sb = new System.Text.StringBuilder();
                bool closed = false;
                while (i < n)
                {
                    if (input[i] == '"')
                    {
                        closed = true;
                        i++;
                        break;
                    }
                    sb.Append(input[i]);
                    i++;
                }
                if (!closed) throw new FormatException("Unclosed quote in command.");
                token = sb.ToString();
            }
            else
            {
                // Unquoted token: read until next whitespace
                int start = i;
                while (i < n && !char.IsWhiteSpace(input[i])) i++;
                token = input.Substring(start, i - start);
            }

            if (tokenIndex == 0)
                result.Add(token.ToLowerInvariant());
            else
                result.Add(token);

            tokenIndex++;
        }

        return result;
    }
}