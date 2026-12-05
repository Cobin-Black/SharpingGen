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

        // Split into words: words are separated by any whitespace
        string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r', '\f', '\v' }, StringSplitOptions.RemoveEmptyEntries);

        List<string> lines = new List<string>();
        StringBuilder currentLine = new StringBuilder();
        int currentLength = 0; // length of current line content (without leading/trailing spaces)

        foreach (string word in words)
        {
            if (word.Length <= maxWidth)
            {
                // Regular word that fits within maxWidth
                if (currentLength == 0)
                {
                    // Current line is empty, add the word
                    currentLine.Append(word);
                    currentLength = word.Length;
                }
                else
                {
                    // Check if adding the word (with a space) fits
                    int needed = currentLength + 1 + word.Length;
                    if (needed <= maxWidth)
                    {
                        currentLine.Append(' ').Append(word);
                        currentLength = needed;
                    }
                    else
                    {
                        // Current line is full, finalize it
                        lines.Add(currentLine.ToString());
                        currentLine.Clear();
                        currentLine.Append(word);
                        currentLength = word.Length;
                    }
                }
            }
            else
            {
                // Word is longer than maxWidth, needs to be cut
                // First, if current line is not empty, finalize it
                if (currentLength > 0)
                {
                    lines.Add(currentLine.ToString());
                    currentLine.Clear();
                    currentLength = 0;
                }

                // Cut the word into pieces of maxWidth characters
                int wordLen = word.Length;
                int numChunks = (wordLen + maxWidth - 1) / maxWidth;

                for (int i = 0; i < numChunks; i++)
                {
                    int start = i * maxWidth;
                    int len = Math.Min(maxWidth, wordLen - start);
                    string chunk = word.Substring(start, len);

                    if (currentLength == 0)
                    {
                        currentLine.Append(chunk);
                        currentLength = len;
                    }
                    else
                    {
                        // This shouldn't happen for long words since we started on a new line,
                        // but let's handle it just in case
                        int needed = currentLength + 1 + len;
                        if (needed <= maxWidth)
                        {
                            currentLine.Append(' ').Append(chunk);
                            currentLength = needed;
                        }
                        else
                        {
                            lines.Add(currentLine.ToString());
                            currentLine.Clear();
                            currentLine.Append(chunk);
                            currentLength = len;
                        }
                    }
                }
            }
        }

        // Add the last line if it's not empty
        if (currentLength > 0)
        {
            lines.Add(currentLine.ToString());
        }

        return lines;
    }
}