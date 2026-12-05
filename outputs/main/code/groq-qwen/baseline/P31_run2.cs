using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (string.IsNullOrEmpty(message) || bannedWords == null || bannedWords.Count == 0)
            return message;

        // Sort banned words by length descending so longer words are matched first
        var sortedWords = bannedWords
            .Where(w => !string.IsNullOrEmpty(w))
            .OrderByDescending(w => w.Length)
            .ToList();

        if (sortedWords.Count == 0)
            return message;

        // Build a regex pattern that matches whole words (case-insensitive)
        // We need to escape special regex characters in each banned word
        var escapedWords = sortedWords.Select(w => Regex.Escape(w)).ToArray();
        var pattern = @"\b(" + string.Join("|", escapedWords) + @")\b";

        var regex = new Regex(pattern, RegexOptions.IgnoreCase);

        // Replace each match with asterisks of the same length
        result = regex.Replace(message, m => new string('*', m.Value.Length));

        return result;
    }
}