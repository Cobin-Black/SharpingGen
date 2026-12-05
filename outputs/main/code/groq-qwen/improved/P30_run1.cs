using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1) throw new ArgumentOutOfRangeException(nameof(maxWidth));

        var lines = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) return lines;

        string[] words = text.Split(new[] { ' ', '\t', '\n', '\r', '\f', '\v' }, StringSplitOptions.RemoveEmptyEntries);

        int currentLen = 0;
        string current = string.Empty;
        bool lineStarted = false;

        foreach (string word in words)
        {
            if (word.Length <= maxWidth)
            {
                if (currentLen == 0)
                {
                    current = word;
                    currentLen = word.Length;
                }
                else if (currentLen + 1 + word.Length <= maxWidth)
                {
                    current += " " + word;
                    currentLen += 1 + word.Length;
                }
                else
                {
                    lines.Add(current);
                    current = word;
                    currentLen = word.Length;
                }
            }
            else
            {
                if (currentLen > 0)
                {
                    lines.Add(current);
                    current = string.Empty;
                    currentLen = 0;
                }

                int i = 0;
                while (i < word.Length)
                {
                    int take = Math.Min(maxWidth, word.Length - i);
                    string piece = word.Substring(i, take);

                    if (currentLen == 0)
                    {
                        current = piece;
                        currentLen = piece.Length;
                    }
                    else if (currentLen + 1 + piece.Length <= maxWidth)
                    {
                        current += " " + piece;
                        currentLen += 1 + piece.Length;
                    }
                    else
                    {
                        lines.Add(current);
                        current = piece;
                        currentLen = piece.Length;
                    }

                    i += take;
                }
            }
        }

        if (currentLen > 0) lines.Add(current);
        return lines;
    }
}