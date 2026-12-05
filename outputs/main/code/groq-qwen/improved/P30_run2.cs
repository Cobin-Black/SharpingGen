using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1) throw new ArgumentOutOfRangeException(nameof(maxWidth));
        if (string.IsNullOrWhiteSpace(text)) return new List<string>();

        string[] words = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        List<string> lines = new List<string>();
        int currentLen = 0;
        int currentWordStart = 0;   // index within current word of the next piece to emit
        bool inWord = false;        // are we currently inside a (possibly long) word?

        foreach (string word in words)
        {
            int wordLen = word.Length;

            if (inWord)
            {
                // We were in a long word; current line already has part of it.
                // Try to continue with the rest of this word, possibly cut further.
                int remaining = wordLen - currentWordStart;
                int available = maxWidth - currentLen;
                int take = Math.Min(remaining, available);
                if (take <= 0)
                {
                    // No room at all on this line: close it and start a new one.
                    lines.Add(word.Substring(currentWordStart, remaining));
                    currentLen = 0;
                    // Now re-evaluate on the fresh line.
                    available = maxWidth;
                    take = Math.Min(remaining, available);
                }
                currentLen += take;
                currentWordStart += take;
                if (currentWordStart >= wordLen)
                {
                    inWord = false;
                    // Word fully placed. If line is full, nothing else to do here.
                }
                // If still inWord, the word continues on next iteration? No — word is done for this call.
                // Actually we must handle: if currentLen == maxWidth, the next word (outer loop) will wrap.
                // But we may still have more of THIS word? No, take consumed up to wordLen.
                // So inWord is false now.
                continue;
            }

            // Not currently inside a long word.
            if (wordLen <= maxWidth)
            {
                // Normal word: fits entirely in maxWidth.
                int needed = currentLen == 0 ? wordLen : currentLen + 1 + wordLen;
                if (needed <= maxWidth)
                {
                    // Fits on current line.
                    currentLen = needed;
                }
                else
                {
                    // Wrap: close current line, start new with this word.
                    lines.Add("");  // placeholder; we rebuild lines differently below.
                    currentLen = wordLen;
                }
            }
            else
            {
                // Word longer than maxWidth.
                if (currentLen > 0)
                {
                    // Current line not empty: close it first.
                    lines.Add("");  // placeholder
                    currentLen = 0;
                }
                // Cut the word into maxWidth pieces.
                inWord = true;
                currentWordStart = 0;
                int available = maxWidth;
                int take = Math.Min(wordLen, available);
                currentLen = take;
                currentWordStart = take;
                if (currentWordStart >= wordLen)
                {
                    inWord = false;
                }
            }
        }

        // The above approach with placeholders is messy. Let me redo cleanly.
        // Rebuild from scratch with a cleaner state machine.
        return WrapTextClean(text, maxWidth);
    }

    private static List<string> WrapTextClean(string text, int maxWidth)
    {
        string[] words = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        List<string> lines = new List<string>();
        int currentLen = 0;
        bool inLongWord = false;
        int longWordPos = 0;   // how many chars of the current long word have been placed

        for (int wi = 0; wi < words.Length; wi++)
        {
            string word = words[wi];
            int wordLen = word.Length;

            if (inLongWord)
            {
                // Continue placing the rest of the long word.
                int remaining = wordLen - longWordPos;
                int available = maxWidth - currentLen;
                if (available <= 0)
                {
                    // Close current line, start new.
                    lines.Add("");
                    currentLen = 0;
                    available = maxWidth;
                }
                int take = Math.Min(remaining, available);
                // We'll append to the last line.
                lines[lines.Count - 1] += word.Substring(longWordPos, take);
                currentLen += take;
                longWordPos += take;
                if (longWordPos >= wordLen)
                {
                    inLongWord = false;
                }
                continue;
            }

            if (wordLen <= maxWidth)
            {
                int needed = currentLen == 0 ? wordLen : currentLen + 1 + wordLen;
                if (needed <= maxWidth)
                {
                    if (currentLen == 0)
                    {
                        lines.Add(word);
                        currentLen = wordLen;
                    }
                    else
                    {
                        lines[lines.Count - 1] += " " + word;
                        currentLen = needed;
                    }
                }
                else
                {
                    lines.Add(word);
                    currentLen = wordLen;
                }
            }
            else
            {
                // Word longer than maxWidth.
                if (currentLen > 0)
                {
                    // Close current line.
                    lines.Add("");
                    currentLen = 0;
                }
                // Start cutting the word.
                int take = Math.Min(wordLen, maxWidth);
                lines.Add(word.Substring(0, take));
                currentLen = take;
                longWordPos = take;
                if (longWordPos >= wordLen)
                {
                    inLongWord = false;
                }
                else
                {
                    inLongWord = true;
                }
            }
        }

        return lines;
    }
}