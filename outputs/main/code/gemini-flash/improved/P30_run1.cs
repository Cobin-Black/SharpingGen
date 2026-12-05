using System;
using System.Collections.Generic;
using System.Text;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxWidth));
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<string>();
        }

        string[] words = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        List<string> result = new List<string>();
        StringBuilder currentLine = new StringBuilder();

        foreach (string word in words)
        {
            if (word.Length > maxWidth)
            {
                if (currentLine.Length > 0)
                {
                    result.Add(currentLine.ToString());
                    currentLine.Clear();
                }

                int index = 0;
                while (index < word.Length)
                {
                    int chunkSize = Math.Min(maxWidth, word.Length - index);
                    string chunk = word.Substring(index, chunkSize);

                    if (chunk.Length == maxWidth)
                    {
                        result.Add(chunk);
                    }
                    else
                    {
                        currentLine.Append(chunk);
                    }

                    index += chunkSize;
                }
            }
            else
            {
                if (currentLine.Length == 0)
                {
                    currentLine.Append(word);
                }
                else if (currentLine.Length + 1 + word.Length <= maxWidth)
                {
                    currentLine.Append(' ').Append(word);
                }
                else
                {
                    result.Add(currentLine.ToString());
                    currentLine.Clear();
                    currentLine.Append(word);
                }
            }
        }

        if (currentLine.Length > 0)
        {
            result.Add(currentLine.ToString());
        }

        return result;
    }
}