using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxWidth), "maxWidth must be at least 1.");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<string>();
        }

        // Split text by any whitespace character, ignoring empty entries
        string[] words = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        List<string> result = new List<string>();
        string currentLine = "";

        foreach (string word in words)
        {
            if (word.Length > maxWidth)
            {
                // A long word starts on a new line if current line is not empty
                if (currentLine.Length > 0)
                {
                    result.Add(currentLine);
                    currentLine = "";
                }

                // Break long word into chunks of maxWidth
                int index = 0;
                while (index < word.Length)
                {
                    int len = Math.Min(maxWidth, word.Length - index);
                    string chunk = word.Substring(index, len);

                    if (chunk.Length == maxWidth)
                    {
                        result.Add(chunk);
                    }
                    else
                    {
                        currentLine = chunk;
                    }

                    index += len;
                }
            }
            else
            {
                if (currentLine.Length == 0)
                {
                    currentLine = word;
                }
                else if (currentLine.Length + 1 + word.Length <= maxWidth)
                {
                    currentLine += " " + word;
                }
                else
                {
                    result.Add(currentLine);
                    currentLine = word;
                }
            }
        }

        if (currentLine.Length > 0)
        {
            result.Add(currentLine);
        }

        return result;
    }
}