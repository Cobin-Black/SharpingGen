using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1) throw new ArgumentOutOfRangeException(nameof(maxWidth));
        if (string.IsNullOrWhiteSpace(text)) return new List<string>();

        var result = new List<string>();
        var words = text.Split(new[] { ' ', '\t', '\r', '\n', '\f', '\v' }, StringSplitOptions.RemoveEmptyEntries);

        int currentLen = 0;
        bool lineHasContent = false;

        foreach (var word in words)
        {
            if (word.Length <= maxWidth)
            {
                int needed = lineHasContent ? currentLen + 1 + word.Length : word.Length;
                if (needed <= maxWidth)
                {
                    result.Add(word);
                    currentLen = needed;
                    lineHasContent = true;
                }
                else
                {
                    // Start a new line with this word
                    result.Add(word);
                    currentLen = word.Length;
                    lineHasContent = true;
                }
            }
            else
            {
                // Word is longer than maxWidth; cut into pieces
                for (int i = 0; i < word.Length; i += maxWidth)
                {
                    int pieceLen = Math.Min(maxWidth, word.Length - i);
                    string piece = word.Substring(i, pieceLen);

                    if (!lineHasContent)
                    {
                        result.Add(piece);
                        currentLen = pieceLen;
                        lineHasContent = true;
                    }
                    else if (currentLen + 1 + pieceLen <= maxWidth)
                    {
                        result.Add(piece);
                        currentLen += 1 + pieceLen;
                    }
                    else
                    {
                        result.Add(piece);
                        currentLen = pieceLen;
                    }
                }
            }
        }

        return result;
    }
}