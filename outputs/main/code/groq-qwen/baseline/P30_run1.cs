using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1)
            throw new ArgumentOutOfRangeException(nameof(maxWidth));

        if (string.IsNullOrWhiteSpace(text))
            return new List<string>();

        // Split into words by any whitespace
        string[] words = text.Split(new[] { ' ', '\t', '\n', '\r', '\f', '\v' }, StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
            return new List<string>();

        List<string> lines = new List<string>();
        StringBuilder currentLine = new StringBuilder();
        int currentLength = 0; // length of currentLine content (without trailing space)

        void FlushLine()
        {
            if (currentLength > 0)
            {
                lines.Add(currentLine.ToString());
                currentLine.Clear();
                currentLength = 0;
            }
        }

        foreach (string word in words)
        {
            if (word.Length > maxWidth)
            {
                // Word is longer than maxWidth; cut into pieces
                // First, if current line is not empty, flush it
                if (currentLength > 0)
                {
                    FlushLine();
                }

                // Now add pieces of the word
                int start = 0;
                while (start < word.Length)
                {
                    int pieceLen = Math.Min(maxWidth, word.Length - start);
                    string piece = word.Substring(start, pieceLen);

                    if (currentLength == 0)
                    {
                        currentLine.Append(piece);
                        currentLength += pieceLen;
                    }
                    else
                    {
                        // Check if we can add this piece with a space
                        int needed = 1 + pieceLen;
                        if (currentLength + needed <= maxWidth)
                        {
                            currentLine.Append(' ');
                            currentLine.Append(piece);
                            currentLength += needed;
                        }
                        else
                        {
                            // Flush current line and start new line with this piece
                            FlushLine();
                            currentLine.Append(piece);
                            currentLength = pieceLen;
                        }
                    }

                    start += pieceLen;

                    // If we've processed the full word, don't flush yet
                    // because subsequent words might fit on the same line
                    if (start >= word.Length)
                    {
                        break;
                    }
                }
            }
            else
            {
                // Word fits in maxWidth
                if (currentLength == 0)
                {
                    currentLine.Append(word);
                    currentLength += word.Length;
                }
                else
                {
                    int needed = 1 + word.Length;
                    if (currentLength + needed <= maxWidth)
                    {
                        currentLine.Append(' ');
                        currentLine.Append(word);
                        currentLength += needed;
                    }
                    else
                    {
                        FlushLine();
                        currentLine.Append(word);
                        currentLength = word.Length;
                    }
                }
            }
        }

        // Flush last line
        if (currentLength > 0)
        {
            lines.Add(currentLine.ToString());
        }

        return lines;
    }
}