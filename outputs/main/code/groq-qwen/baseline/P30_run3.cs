using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1)
            throw new ArgumentOutOfRangeException(nameof(maxWidth), "maxWidth must be at least 1.");

        if (string.IsNullOrWhiteSpace(text))
            return new List<string>();

        // Split into words by any whitespace
        string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r', '\f', '\v' }, StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
            return new List<string>();

        List<string> lines = new List<string>();
        string currentLine = "";

        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];

            if (currentLine.Length == 0)
            {
                // Current line is empty
                if (word.Length <= maxWidth)
                {
                    currentLine = word;
                }
                else
                {
                    // Word is longer than maxWidth, cut into pieces
                    int pos = 0;
                    bool firstPiece = true;
                    while (pos < word.Length)
                    {
                        int pieceLen = Math.Min(maxWidth, word.Length - pos);
                        string piece = word.Substring(pos, pieceLen);
                        if (firstPiece)
                        {
                            currentLine = piece;
                            firstPiece = false;
                        }
                        else
                        {
                            // This piece starts a new line
                            lines.Add(currentLine);
                            currentLine = piece;
                        }
                        pos += pieceLen;
                    }
                    // After cutting the word, currentLine holds the last piece
                    // More words may be appended to it if they fit
                }
            }
            else
            {
                // Current line is not empty
                if (word.Length <= maxWidth)
                {
                    // Check if adding this word fits: currentLine + " " + word
                    int needed = currentLine.Length + 1 + word.Length;
                    if (needed <= maxWidth)
                    {
                        currentLine = currentLine + " " + word;
                    }
                    else
                    {
                        // Doesn't fit, start a new line
                        lines.Add(currentLine);
                        currentLine = word;
                    }
                }
                else
                {
                    // Word is longer than maxWidth
                    // Start a new line with the first piece
                    lines.Add(currentLine);
                    int pos = 0;
                    bool firstPiece = true;
                    while (pos < word.Length)
                    {
                        int pieceLen = Math.Min(maxWidth, word.Length - pos);
                        string piece = word.Substring(pos, pieceLen);
                        if (firstPiece)
                        {
                            currentLine = piece;
                            firstPiece = false;
                        }
                        else
                        {
                            // This piece starts a new line
                            lines.Add(currentLine);
                            currentLine = piece;
                        }
                        pos += pieceLen;
                    }
                    // currentLine holds the last piece of the long word
                }
            }
        }

        if (currentLine.Length > 0)
        {
            lines.Add(currentLine);
        }

        return lines;
    }
}